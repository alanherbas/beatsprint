param([string]$ProjectRoot=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path,[string]$RunPrefix='Delivery')
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $ProjectRoot
$executable=Join-Path $ProjectRoot 'Builds/Phase12/WindowsReview/Beatsprint.exe'
if(!(Test-Path -LiteralPath $executable)){throw 'Build the Windows review first.'}
$env:BEATSPRINT_TEST_AUDIO=Join-Path $ProjectRoot 'Backups/Phase082Tools/Fixtures'
$env:BEATSPRINT_AAC_FIXTURE=Join-Path $ProjectRoot 'Backups/Phase093bTools/Fixtures/pulse.m4a'
$cases=@(
 @{Name=($RunPrefix+'Presentation');Flag='--bs-phase12'},
 @{Name=($RunPrefix+'Tutorial');Flag='--bs-phase11'},
 @{Name=($RunPrefix+'Audio');Flag='--bs-fast-audio'},
 @{Name=($RunPrefix+'Palette');Flag='--bs-palette-modal'}
)
$failures=0
foreach($case in $cases){
 $env:BEATSPRINT_TEST_OUTPUT=Join-Path $ProjectRoot ('TestResults/Phase12/'+$case.Name)
 if(Test-Path -LiteralPath $env:BEATSPRINT_TEST_OUTPUT){throw ('Use a fresh evidence folder; refusing to replace '+$case.Name)}
 New-Item -ItemType Directory -Path $env:BEATSPRINT_TEST_OUTPUT | Out-Null
 Write-Output ('START '+$case.Name)
 $player=Start-Process -FilePath $executable -ArgumentList @('--bs-selftest','--bs-phase095',$case.Flag,'-screen-fullscreen','0','-logFile',('"'+(Join-Path $env:BEATSPRINT_TEST_OUTPUT 'Player.log')+'"')) -PassThru -WindowStyle Hidden
 if(!$player.WaitForExit(900000)){$player.Kill();throw ('QA timeout '+$case.Name)}
 $report=Join-Path $env:BEATSPRINT_TEST_OUTPUT 'Verification.txt'
 if(Test-Path -LiteralPath $report){Get-Content -LiteralPath $report -Tail 1 | Write-Output}
 if($player.ExitCode -ne 0){$failures++;Write-Output ('FAILED '+$case.Name+' exit='+$player.ExitCode)}
}
(Get-FileHash -LiteralPath 'Builds/Phase12/WindowsReview/Beatsprint_Data/Managed/Assembly-CSharp.dll').Hash | Set-Content 'TestResults/Phase12/DeliveryAssemblySHA256.txt'
if($failures){throw ($failures.ToString()+' QA groups failed; retain logs.')}
