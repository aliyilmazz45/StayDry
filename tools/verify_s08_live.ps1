$ErrorActionPreference='Stop'
$taskRoot=Split-Path $PSScriptRoot -Parent;$u='C:/Users/LENOVO/AppData/Local/Unity/bin/unity.exe';$p=Join-Path $taskRoot StayDry;$e=Join-Path $taskRoot 'docs/evidence/S08'
$source=Get-Content (Join-Path $PSScriptRoot 'unity/ProbeS08.cs') -Raw;$probe=Join-Path $PSScriptRoot 'unity/S08CurrentProbe.cs'
function Probe([string]$action,[string]$name){$source.Replace('SessionState.GetString("S08.Action","Read")',('"'+$action+'"'))|Set-Content $probe -Encoding UTF8;$out=Join-Path $e ($name+'.json');& $u command script eval --caller plugin --skill unity-cli --project-path $p --format json -- --file $probe > $out;if($LASTEXITCODE -ne 0){throw ('Probe failed '+$name)};return(Get-Content $out -Raw|ConvertFrom-Json)}
function WaitPaused([string]$name){for($n=0;$n -lt 45;$n++){$value=Probe Read ($name+'-'+$n);if($value.state -eq 'Paused'){return $value};Start-Sleep -Milliseconds 80};throw ('Pause deadline '+$name)}
function Capture([string]$name){& $u command capture game_view --caller plugin --skill unity-cli --project-path $p --format json -- --width 540 --height 960 --output-path (Join-Path $e ($name+'.png')) > (Join-Path $e ('capture-'+$name+'.json'));if($LASTEXITCODE -ne 0){throw 'Capture failed'}}
$null=Probe Default default-start;$normal=WaitPaused normal
if($normal.vehicles -ne 1 -or $normal.roads -ne 'Left' -or $normal.views[0].kind -ne 'Motorcycle' -or -not $normal.views[0].inCamera){throw 'Normal first motor/visibility failed'}
Capture TrafficMotorcycle
$freeze=Probe Read pause-later
if($freeze.time -ne $normal.time -or $freeze.views[0].z -ne $normal.views[0].z){throw 'Pause did not freeze vehicle/clock'}
$swap=Probe Swap model-swap;$restore=Probe Restore model-restore
$null=Probe DefaultFinish normal-finish-start;$finished=WaitPaused normal-finish
if($finished.spawned -ne 3 -or $finished.rejected -ne 0 -or $finished.vehicles -ne 0 -or $finished.roads -ne 'None' -or [Math]::Abs($finished.health-90) -gt .001){throw 'Normal sequence completion failed'}
$null=Probe Bus bus-start;$bus=WaitPaused bus
if($bus.views[0].kind -ne 'Minibus' -or -not $bus.views[0].inCamera){throw 'Minibus view failed'}
Capture TrafficMinibus
$null=Probe WaveOnly wave-only-start;$water=WaitPaused water
if($water.vehicles -ne 0 -or $water.roads -ne 'Both' -or $water.waves.Count -lt 1){throw 'Vehicle exit released water reservation early'}
Capture WaveReservation
$blocked=Probe TryOther blocked-opposite
if($blocked.requestAccepted -ne $false -or $blocked.vehicles -ne 0 -or $blocked.roads -ne 'Both'){throw 'Opposite motor accepted during water reservation'}
$null=Probe Free free-start;$free=WaitPaused free
if($free.roads -ne 'None' -or $free.vehicles -ne 0){throw 'Reservation did not release'}
$accepted=Probe AcceptRight accepted-after-water
if($accepted.requestAccepted -ne $true -or $accepted.roads -ne 'Right'){throw 'New right motor rejected after release'}
$null=Probe Pair pair-start;$pair=WaitPaused pair
if($pair.vehicles -ne 2 -or $pair.roads -ne 'Both' -or @($pair.views|Where-Object kind -ne Motorcycle).Count -ne 0 -or @($pair.views.id|Select-Object -Unique).Count -ne 2){throw 'Pair was not atomic/two distinct motorcycles'}
Capture TrafficMotorPair
$pairBlocked=Probe TryCar pair-blocked-car
if($pairBlocked.requestAccepted -ne $false){throw 'Car overlapped motor pair'}
$null=Probe FinishPair pair-finish-start;$pairDone=WaitPaused pair-finish
if($pairDone.roads -ne 'None' -or $pairDone.vehicles -ne 0){throw 'Pair did not finish/release'}
$null=Probe Car car-start;$car=WaitPaused car;Capture TrafficCar
$profiles=@()
foreach($pattern in @('MotorcycleLeft','MotorcycleRight','CarLeft','CarRight','MinibusLeft','MinibusRight','MotorcyclePair')){$created=Probe ('Profile:'+$pattern) ('profile-create-'+$pattern);$profile=Probe Read ('profile-'+$pattern);if($created.requestAccepted -ne $true -or $profile.vehicles -ne $(if($pattern -eq 'MotorcyclePair'){2}else{1}) -or @($profile.views|Where-Object {-not $_.inCamera -or $_.renderers -lt 1}).Count -gt 0){throw ('Profile failed '+$pattern)};$profiles+=[pscustomobject]@{pattern=$pattern;result=$profile}}
$core=Probe Core prior-core-start
[pscustomobject]@{normal=$normal;pause=$freeze;swap=$swap;restore=$restore;normalFinished=$finished;bus=$bus;waterOnly=$water;blocked=$blocked;free=$free;accepted=$accepted;pair=$pair;pairBlocked=$pairBlocked;pairFinished=$pairDone;car=$car;profiles=$profiles;core=$core}|ConvertTo-Json -Depth 10|Set-Content (Join-Path $e 'live-cycle.json') -Encoding UTF8
Write-Output 'S08 actual traffic/visibility/reservation/pair/model/pause/reset checks passed'
