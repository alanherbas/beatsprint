param([string]$ProjectRoot=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path,[string]$RunPrefix='Delivery',[switch]$CharacterOnly,[string]$Only="",[switch]$BakeLegacy)
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $ProjectRoot
$executable=Join-Path $ProjectRoot 'Builds/Beatsprint_Final/Beatsprint.exe'
if(!(Test-Path -LiteralPath $executable)){throw 'Build the Windows review first.'}
$env:BEATSPRINT_TEST_AUDIO=Join-Path $ProjectRoot 'Backups/Phase082Tools/Fixtures'
$env:BEATSPRINT_AAC_FIXTURE=Join-Path $ProjectRoot 'Backups/Phase093bTools/Fixtures/pulse.m4a'
$cases=@(
 @{Name=($RunPrefix+'Presentation');Flag='--bs-phase12'},
 @{Name=($RunPrefix+'Tutorial');Flag='--bs-phase11'},
 @{Name=($RunPrefix+'Audio');Flag='--bs-fast-audio'},
 @{Name=($RunPrefix+'Palette');Flag='--bs-palette-modal'},
 @{Name=($RunPrefix+'Portable');Flag='--bs-package095';Portable=$true},
 @{Name=($RunPrefix+'Legacy15');Flag='--bs-final-legacy'},
 @{Name=($RunPrefix+'Menu');Flag='--bs-ui-only';Menu=$true},
 @{Name=($RunPrefix+'Integration');Flag='--bs-gameplay-integration';Integration=$true}
)
$failures=0
foreach($case in $cases){
 if($Only -and $case.Flag -ne $Only){continue}
 if($CharacterOnly -and $case.Flag -notin @('--bs-phase12','--bs-phase11')){continue}
 $env:BEATSPRINT_TEST_OUTPUT=Join-Path $ProjectRoot ('TestResults/FinalPolish/'+$case.Name)
 if(Test-Path -LiteralPath $env:BEATSPRINT_TEST_OUTPUT){throw ('Use a fresh evidence folder; refusing to replace '+$case.Name)}
 New-Item -ItemType Directory -Path $env:BEATSPRINT_TEST_OUTPUT | Out-Null
 Write-Output ('START '+$case.Name)
 $testArgs=@('--bs-selftest','--bs-phase095',$case.Flag);if($case.Flag -eq '--bs-phase12'){$testArgs+='--bs-final-polish'}
 if($BakeLegacy -and $case.Flag -eq '--bs-final-legacy'){$testArgs+='--bs-legacy-bake'}
 if($case.Portable){$testArgs=@('--bs-selftest',$case.Flag)}elseif($case.Integration){$testArgs=@('--bs-selftest','--bs-phase094')}elseif($case.Menu){$testArgs=@('--bs-selftest','--bs-phase094',$case.Flag)}
 $player=Start-Process -FilePath $executable -ArgumentList ($testArgs+@('-screen-fullscreen','0','-logFile',('"'+(Join-Path $env:BEATSPRINT_TEST_OUTPUT 'Player.log')+'"'))) -PassThru -WindowStyle Hidden
 if(!$player.WaitForExit(900000)){$player.Kill();throw ('QA timeout '+$case.Name)}
 $report=Join-Path $env:BEATSPRINT_TEST_OUTPUT $(if($case.Portable){'Package.txt'}elseif($case.Menu){'UiReview.txt'}elseif($case.Integration){'Integration.txt'}else{'Verification.txt'})
 if(Test-Path -LiteralPath $report){Get-Content -LiteralPath $report -Tail 1 | Write-Output}
 if($player.ExitCode -ne 0){$failures++;Write-Output ('FAILED '+$case.Name+' exit='+$player.ExitCode)}
}
(Get-FileHash -LiteralPath 'Builds/Beatsprint_Final/Beatsprint_Data/Managed/Assembly-CSharp.dll').Hash | Set-Content 'TestResults/FinalPolish/DeliveryAssemblySHA256.txt'
if($failures){throw ($failures.ToString()+' QA groups failed; retain logs.')}
