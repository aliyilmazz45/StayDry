$ErrorActionPreference='Stop'
$taskRoot=Split-Path $PSScriptRoot -Parent
$u='C:/Users/LENOVO/AppData/Local/Unity/bin/unity.exe';$p=Join-Path $taskRoot StayDry;$e=Join-Path $taskRoot 'docs/evidence/S07'
$source=Get-Content (Join-Path $PSScriptRoot 'unity/ProbeS07.cs') -Raw;$probe=Join-Path $PSScriptRoot 'unity/S07CurrentProbe.cs'
function Probe([string]$action,[string]$name) {
    $source.Replace('SessionState.GetString("S07.Action","Read")',('"'+$action+'"'))|Set-Content $probe -Encoding UTF8
    $out=Join-Path $e ($name+'.json'); & $u command script eval --caller plugin --skill unity-cli --project-path $p --format json -- --file $probe > $out
    if($LASTEXITCODE -ne 0){throw ('Probe failed: '+$name)}
    return (Get-Content $out -Raw|ConvertFrom-Json)
}
function WaitPaused([string]$name) {
    for($n=0;$n -lt 28;$n++) {$value=Probe Read ($name+'-'+$n);if($value.state -eq 'Paused'){return $value};Start-Sleep -Milliseconds 120}
    throw ('Capture deadline exceeded '+$name)
}
function Capture([string]$name) {& $u command capture game_view --caller plugin --skill unity-cli --project-path $p --format json -- --width 540 --height 960 --output-path (Join-Path $e ($name+'.png')) > (Join-Path $e ('capture-'+$name+'.json'));if($LASTEXITCODE -ne 0){throw 'Capture failed'}}
$null=Probe Baseline baseline-start;$baseline=WaitPaused baseline
if($baseline.hits -ne 1 -or [Math]::Abs($baseline.health-90) -gt .001 -or $baseline.waves.Count -ne 1){throw 'Baseline hit mismatch'}
Capture SplashCar
$swap=Probe Swap live-swap
$freeze=Probe Read live-paused-later
if($freeze.time -ne $baseline.time -or $freeze.health -ne $baseline.health){throw 'Pause did not freeze wave clock/health'}
$null=Probe Backtrack backtrack-start;$backtrack=WaitPaused backtrack
if($backtrack.hits -ne 1 -or [Math]::Abs($backtrack.health-90) -gt .001 -or $backtrack.minimumBackZ -ge $baseline.z){throw 'Backtrack repeat damage or no actual backward step'}
$null=Probe SecondProtected second-start;$second=WaitPaused second
if($second.hits -ne 2 -or [Math]::Abs($second.applied-6) -gt .001){throw 'Protected minibus mismatch'}
Capture SplashMinibus
$null=Probe Protected protected-start;$protected=WaitPaused protected
if($protected.hits -ne 1 -or [Math]::Abs($protected.health-97) -gt .001){throw 'Correct side did not reduce damage'}
Capture SplashProtected
$null=Probe WrongSide wrong-start;$wrong=WaitPaused wrong
if($wrong.hits -ne 1 -or [Math]::Abs($wrong.health-90) -gt .001){throw 'Wrong side reduced damage'}
$null=Probe Dry dry-start;$dry=WaitPaused dry
if($dry.hits -ne 0 -or $dry.emitted -ne 0 -or $dry.health -ne 100){throw 'Dry road emitted or hit'}
[pscustomobject]@{baseline=$baseline;pause=$freeze;swap=$swap;backtrack=$backtrack;second=$second;protected=$protected;wrong=$wrong;dry=$dry}|ConvertTo-Json -Depth 8|Set-Content (Join-Path $e 'live-cycle.json') -Encoding UTF8
Write-Output 'S07 real clock/vehicle/wave/health/shield/backtrack/dry/pause checks passed'
