param([string[]]$Cases=@('P0','Experience','Ui','Library','Tutorial','Palette','CheckpointAudio','Physics','Visual','ContentInteraction','Critical'),[string]$Prefix=('QA_'+(Get-Date -Format 'HHmmss')),[string]$Binary='Builds/Beatsprint_DeliveryQA/Beatsprint.exe')
$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $root
$env:BEATSPRINT_TEST_AUDIO=Join-Path $root 'Backups/Phase082Tools/Fixtures'
$env:BEATSPRINT_CALIBRATION_FIXTURE=Join-Path $root 'CONTEXTO IA/Calibration/AuthorCalibration_20261214.json'
$env:BEATSPRINT_AAC_FIXTURE=Join-Path $root 'Backups/Phase093bTools/Fixtures/pulse.m4a'
$flags=@{Signals='--bs-delivery-signals';Cache='--bs-delivery-cache';Night='--bs-delivery-visual';Geometry='--bs-delivery-geometry';Audio='--bs-delivery-audio';P0='--bs-polish-p0';Experience='--bs-polish-experience';Ui='--bs-closure-ui';Library='--bs-closure-library';Tutorial='--bs-phase11';Palette='--bs-palette-modal';CheckpointAudio='--bs-fast-audio';Visual='--bs-closure-visual';ContentInteraction='--bs-closure-content';Critical='--bs-closure-critical';Selectors='--bs-polish-selectors';Dialogs='--bs-ui-probe';Legacy='--bs-final-legacy'}
$failed=0
foreach($case in $Cases){$out=Join-Path $root ('TestResults/Delivery20261214/'+$Prefix+'_'+$case);if(Test-Path -LiteralPath $out){throw 'Refusing to overwrite evidence'};New-Item -ItemType Directory -Path $out|Out-Null;$env:BEATSPRINT_TEST_OUTPUT=$out;$argsTest=@('--bs-selftest','--bs-phase095',$flags[$case]);if($case-eq'Physics'){$argsTest=@('--bs-selftest','--bs-phase094')}elseif(!$flags.ContainsKey($case)){throw ('Unknown case '+$case)};if($case-eq'ContentInteraction'){$argsTest+='--bs-content-interaction'}
 Write-Output ('START '+$case);$p=Start-Process -FilePath (Join-Path $root $Binary) -ArgumentList ($argsTest+@('-screen-fullscreen','0','-logFile',('"'+$out+'/Player.log"'))) -PassThru;$start=Get-Date;$next=30;while(!$p.WaitForExit(1000)){if(((Get-Date)-$start).TotalSeconds-ge$next){Write-Output ('RUNNING '+$case+' '+$next+'s');$next+=30};if(((Get-Date)-$start).TotalSeconds-gt930){$null=$p.CloseMainWindow();throw ('QA timeout '+$case)}};$p.Refresh();$report=Join-Path $out $(if($case-eq'Physics'){'Integration.txt'}else{'Verification.txt'});$tail=Get-Content -LiteralPath $report -Tail 1;Write-Output ($case+' exit='+$p.ExitCode+' '+$tail);if($p.ExitCode-ne0-or$tail-notmatch '^PASS COMPLETE .*errors=0$'){$failed++}
}
if($failed){throw ($failed.ToString()+' QA groups failed')}
