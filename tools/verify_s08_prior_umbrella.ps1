$ErrorActionPreference='Stop'
$taskRoot=Split-Path $PSScriptRoot -Parent
$u='C:/Users/LENOVO/AppData/Local/Unity/bin/unity.exe'
$p=Join-Path $taskRoot 'StayDry'
$e=Join-Path $taskRoot 'docs/evidence/S08/prior-check/S06'
$template=Get-Content (Join-Path $PSScriptRoot 'unity/ProbeS06.cs') -Raw
$probePath=Join-Path $PSScriptRoot 'unity/S06CurrentProbe.cs'
function Probe([string]$action,[string]$name) {
    $template.Replace('SessionState.GetString("S06.Action","Read")',('"'+$action+'"')) | Set-Content $probePath -Encoding UTF8
    $out=Join-Path $e ($name+'.json')
    & $u command script eval --caller plugin --skill unity-cli --project-path $p --format json -- --file $probePath > $out
    if($LASTEXITCODE -ne 0){throw ('Probe failed: '+$name)}
    return (Get-Content $out -Raw | ConvertFrom-Json)
}
function Capture([string]$name) {
    & $u command capture game_view --caller plugin --skill unity-cli --project-path $p --format json -- --width 540 --height 960 --output-path (Join-Path $e ($name+'.png')) > (Join-Path $e ('capture-'+$name+'.json'))
    if($LASTEXITCODE -ne 0){throw ('Capture failed: '+$name)}
}
$reset=Probe Restart live-restart
$null=Probe Left live-left-command
$left=Probe Read live-left
if($left.side -ne -1 -or $left.rainBlocked -or [Math]::Abs($left.splashLeft-.3) -gt .0001){throw 'Left protection mismatch'}
$null=Probe Right live-right-command
$right=Probe Read live-right
if($right.side -ne 1 -or $right.used -le $left.used){throw 'Switch reset budget or direction mismatch'}
Capture UmbrellaHeld
$swap=Probe Swap live-swap
$cooldown=$null
for($n=0;$n -lt 12;$n++) {
    $value=Probe Read ('live-timeline-'+$n)
    if($value.phase -eq 'Cooldown'){$cooldown=$value;break}
    Start-Sleep -Milliseconds 150
}
if($null -eq $cooldown -or $cooldown.used -ne 5 -or $cooldown.side -ne 0 -or -not $cooldown.rainBlocked -or $cooldown.inputSide -ne 1){throw 'Forced return mismatch'}
Capture UmbrellaCooldown
$ready=$null
for($n=0;$n -lt 12;$n++) {
    $value=Probe Read ('live-wait-'+$n)
    if($value.phase -eq 'Overhead'){$ready=$value;break}
    Start-Sleep -Milliseconds 150
}
if($null -eq $ready -or -not $ready.neutralRequired -or $ready.side -ne 0){throw 'Held input automatically restarted'}
Capture UmbrellaNeutral
$null=Probe Right live-stale-drag
$stale=Probe Read live-stale-read
if($stale.side -ne 0){throw 'Stale held input activated'}
$null=Probe Center live-center
$null=Probe Right live-fresh-right-command
$fresh=Probe Read live-fresh-right
if($fresh.side -ne 1 -or $fresh.used -ge 5){throw 'Fresh neutral entry failed'}
$null=Probe Pause live-pause-command
$paused=Probe Read live-paused
Start-Sleep -Milliseconds 700
$pausedLater=Probe Read live-paused-later
if($paused.activeSeconds -ne $pausedLater.activeSeconds -or $paused.cooldown -ne $pausedLater.cooldown -or $paused.side -ne 0){throw 'Pause did not freeze cooldown/clock'}
$null=Probe Resume live-resume
$resumed=Probe Read live-resumed
if($resumed.cooldown -ge $paused.cooldown -and $resumed.cooldown -gt 0){throw 'Resume did not advance cooldown'}
$restart=Probe Restart live-restart-final
if($restart.cooldown -ne 0 -or $restart.used -ne 0 -or $restart.run -eq $fresh.run){throw 'New run did not reset state'}
[pscustomobject]@{left=$left;right=$right;forced=$cooldown;ready=$ready;fresh=$fresh;paused=$paused;pausedLater=$pausedLater;restart=$restart;swap=$swap} | ConvertTo-Json -Depth 6 | Set-Content (Join-Path $e 'live-cycle.json') -Encoding UTF8
Write-Output 'Live shared-clock/pointer/forced-return/rearm/pause/restart checks passed'

