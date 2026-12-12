param([ValidateSet('Critical','Audio','Hud','Ui','Visual','Final')][string]$Stage='Critical')
$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $root
$settings=@{}
foreach($name in @('ProjectSettings.asset','EditorBuildSettings.asset','UnityConnectSettings.asset')){$path=Join-Path $root ('ProjectSettings/'+$name);$settings[$path]=[IO.File]::ReadAllBytes($path)}
try{$p=Start-Process -FilePath 'C:/Program Files/Unity/Hub/Editor/6000.5.5f1/Editor/Unity.exe' -ArgumentList @('-batchmode','-quit','-projectPath',('"'+$root+'"'),'-executeMethod',('Beatsprint.Editor.ClosureBuild.'+$Stage),'-logFile',('TestResults/Closure20261212/'+$Stage+'Build.log')) -PassThru -WindowStyle Hidden;$p.WaitForExit();if($p.ExitCode-ne 0){throw ('Unity closure build failed: '+$Stage)}}finally{foreach($path in $settings.Keys){[IO.File]::WriteAllBytes($path,$settings[$path])}}
