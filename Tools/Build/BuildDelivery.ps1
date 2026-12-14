param()
$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $root
$saved=@{}
foreach($name in @('ProjectSettings.asset','EditorBuildSettings.asset','UnityConnectSettings.asset')){$path=Join-Path $root ('ProjectSettings/'+$name);$saved[$path]=[IO.File]::ReadAllBytes($path)}
try{$p=Start-Process -FilePath 'C:/Program Files/Unity/Hub/Editor/6000.5.5f1/Editor/Unity.exe' -ArgumentList @('-batchmode','-quit','-projectPath',('"'+$root+'"'),'-executeMethod','Beatsprint.Editor.DeliveryBuild.QA','-logFile','TestResults/Delivery20261214/Build.log') -PassThru -WindowStyle Hidden;$p.WaitForExit();if($p.ExitCode-ne0){throw 'Polish build failed'}}finally{foreach($path in $saved.Keys){[IO.File]::WriteAllBytes($path,$saved[$path])}}
