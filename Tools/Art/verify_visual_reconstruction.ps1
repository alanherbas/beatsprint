param([string]$ProjectRoot=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path,[string]$RunPrefix='Delivery',[switch]$CharacterOnly)
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $ProjectRoot
$executable=Join-Path $ProjectRoot 'Builds/Phase12/Reconstruction/Beatsprint.exe'
if(!(Test-Path -LiteralPath $executable)){throw 'Build the Windows review first.'}
$env:BEATSPRINT_TEST_AUDIO=Join-Path $ProjectRoot 'Backups/Phase082Tools/Fixtures'
$env:BEATSPRINT_AAC_FIXTURE=Join-Path $ProjectRoot 'Backups/Phase093bTools/Fixtures/pulse.m4a'
$cases=@(
 @{Name=($RunPrefix+'Presentation');Flag='--bs-phase12'},
 @{Name=($RunPrefix+'Tutorial');Flag='--bs-phase11'},
 @{Name=($RunPrefix+'Audio');Flag='--bs-fast-audio'},
 @{Name=($RunPrefix+'Palette');Flag='--bs-palette-modal'},
 @{Name=($RunPrefix+'Portable');Flag='--bs-package095';Portable=$true},
 @{Name=($RunPrefix+'Menu');Flag='--bs-ui-only';Menu=$true}
)
$failures=0
foreach($case in $cases){
 if($CharacterOnly -and $case.Flag -notin @('--bs-phase12','--bs-phase11')){continue}
 $env:BEATSPRINT_TEST_OUTPUT=Join-Path $ProjectRoot ('TestResults/Phase12Reconstruction/'+$case.Name)
 if(Test-Path -LiteralPath $env:BEATSPRINT_TEST_OUTPUT){throw ('Use a fresh evidence folder; refusing to replace '+$case.Name)}
 New-Item -ItemType Directory -Path $env:BEATSPRINT_TEST_OUTPUT | Out-Null
 Write-Output ('START '+$case.Name)
 $testArgs=@('--bs-selftest','--bs-phase095',$case.Flag);
 if($case.Portable){$testArgs=@('--bs-selftest',$case.Flag)}elseif($case.Menu){$testArgs=@('--bs-selftest','--bs-phase094',$case.Flag)}
 $player=Start-Process -FilePath $executable -ArgumentList ($testArgs+@('-screen-fullscreen','0','-logFile',('"'+(Join-Path $env:BEATSPRINT_TEST_OUTPUT 'Player.log')+'"'))) -PassThru -WindowStyle Hidden
 if(!$player.WaitForExit(900000)){$player.Kill();throw ('QA timeout '+$case.Name)}
 $report=Join-Path $env:BEATSPRINT_TEST_OUTPUT $(if($case.Portable){'Package.txt'}elseif($case.Menu){'UiReview.txt'}else{'Verification.txt'})
 if(Test-Path -LiteralPath $report){Get-Content -LiteralPath $report -Tail 1 | Write-Output}
 if($player.ExitCode -ne 0){$failures++;Write-Output ('FAILED '+$case.Name+' exit='+$player.ExitCode)}
}
(Get-FileHash -LiteralPath 'Builds/Phase12/Reconstruction/Beatsprint_Data/Managed/Assembly-CSharp.dll').Hash | Set-Content 'TestResults/Phase12Reconstruction/DeliveryAssemblySHA256.txt'
if($failures){throw ($failures.ToString()+' QA groups failed; retain logs.')}
