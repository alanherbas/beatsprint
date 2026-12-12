param([string[]]$Cases=@('Content','Critical','Legacy','Tutorial','Palette','Physics','CheckpointAudio','Presentation','Library'),[string]$Prefix=('FinalQA_'+(Get-Date -Format 'yyyyMMdd_HHmmss')))
$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $root
$relative=(Get-Content -LiteralPath 'TestResults/Closure20261212/PersonalBuildPath.txt' -Raw).Trim()
$executable=Join-Path $root ($relative+'/Beatsprint.exe')
if(!(Test-Path -LiteralPath $executable)){throw 'Verified candidate pointer has no executable'}
$env:BEATSPRINT_TEST_AUDIO=Join-Path $root 'Backups/Phase082Tools/Fixtures'
$env:BEATSPRINT_AAC_FIXTURE=Join-Path $root 'Backups/Phase093bTools/Fixtures/pulse.m4a'
$flags=@{Content='--bs-closure-content';ContentInteraction='--bs-closure-content';Critical='--bs-closure-critical';Legacy='--bs-final-legacy';LegacyBake='--bs-final-legacy';Tutorial='--bs-phase11';Palette='--bs-palette-modal';Physics='--bs-phase094';CheckpointAudio='--bs-fast-audio';Presentation='--bs-phase12';Library='--bs-closure-library';Hud='--bs-closure-hud';Ui='--bs-closure-ui';Visual='--bs-closure-visual';Dialogs='--bs-ui-probe'}
$failures=0
foreach($case in $Cases){
 if(!$flags.ContainsKey($case)){throw ('Unknown QA case '+$case)}
 $out=Join-Path $root ('TestResults/Closure20261212/'+$Prefix+'_'+$case)
 if(Test-Path -LiteralPath $out){throw 'Refusing to overwrite previous QA evidence'}
 New-Item -ItemType Directory -Path $out|Out-Null
 $env:BEATSPRINT_TEST_OUTPUT=$out
 $testArgs=@('--bs-selftest','--bs-phase095',$flags[$case])
 if($case-eq'Physics'){$testArgs=@('--bs-selftest','--bs-phase094')}

 if($case-eq'ContentInteraction'){$testArgs+='--bs-content-interaction'}
 if($case-eq'Presentation'){$testArgs+='--bs-final-polish'}
 if($case-eq'LegacyBake'){$testArgs+='--bs-legacy-bake'}
 Write-Output ('START '+$case+' '+$relative)
 # Visible player is intentional: these are Game View/focus/input checks.
 $player=Start-Process -FilePath $executable -ArgumentList ($testArgs+@('-screen-fullscreen','0','-logFile',('"'+$out+'/Player.log"'))) -PassThru
 $started=Get-Date;$next=30
 while(!$player.WaitForExit(1000)){if(((Get-Date)-$started).TotalSeconds-ge$next){Write-Output ('RUNNING '+$case+' '+$next+'s');$next+=30};if(((Get-Date)-$started).TotalSeconds-gt930){$null=$player.CloseMainWindow();throw ('QA timeout '+$case)}}
 $player.Refresh();$report=Join-Path $out $(if($case-eq'Physics'){'Integration.txt'}else{'Verification.txt'})
 if(!(Test-Path -LiteralPath $report)){$files=@(Get-ChildItem -LiteralPath $out -Filter '*.txt'|Where-Object Name -notmatch 'Player');if($files.Count-eq1){$report=$files[0].FullName}}
 $tail=if(Test-Path -LiteralPath $report){Get-Content -LiteralPath $report -Tail 1}else{'No report'}
 Write-Output ($case+' exit='+$player.ExitCode+' '+$tail)
 if($player.ExitCode-ne0-or$tail-notmatch '^PASS COMPLETE .*errors=0$'){$failures++}
}
if($failures){throw ($failures.ToString()+' QA groups failed; preserve and inspect reports')}
