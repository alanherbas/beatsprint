param([Parameter(Mandatory=$true)][string[]]$Reports)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $root
$folder='Builds/Beatsprint_Final'
$target=(Resolve-Path -LiteralPath $folder).Path
$boundary=(Resolve-Path Builds).Path+[IO.Path]::DirectorySeparatorChar
if(!$target.StartsWith($boundary,[StringComparison]::OrdinalIgnoreCase)){throw 'Package outside project Builds'}
foreach($report in $Reports){$path=Join-Path $root ('TestResults/Delivery20261214/'+$report);if(!(Test-Path -LiteralPath $path)){throw ('Missing evidence '+$report)};$tail=Get-Content -LiteralPath $path -Tail 1;if($tail-notmatch '^PASS COMPLETE .*errors=0$'){throw ('QA not passed '+$report)};Write-Output ($report+' | '+$tail)}
$manifestPath=Join-Path $target 'DemoContent/manifest.json'
$manifest=Get-Content -LiteralPath $manifestPath -Raw -Encoding utf8|ConvertFrom-Json
if($manifest.version-ne2-or$manifest.songs.Count-ne23-or$manifest.legacyLevels.Count-ne15){throw 'Unexpected content catalogue'}
if((Get-FileHash -LiteralPath $manifestPath).Hash-ne(Get-FileHash -LiteralPath 'Content/manifest.json').Hash){throw 'Source and packaged metadata differ'}
$libraryBpm=@(134,148,140,137,98,126,118,140,107,130,130,138,149,138,136,141,121,118,145,112,91,150,145)
$legacyBpm=@(120,138,99,106,135,138,136,150,124,160,149,161,134,145,134)
for($i=0;$i-lt23;$i++){if($manifest.songs[$i].bpm-ne$libraryBpm[$i]){throw 'Library author BPM mismatch'}}
for($i=0;$i-lt15;$i++){if($manifest.legacyLevels[$i].bpm-ne$legacyBpm[$i]){throw 'Legacy author BPM mismatch'}}
$entries=@($manifest.songs)+@($manifest.legacyLevels)+@($manifest.shellAudio.menu,$manifest.shellAudio.victory,$manifest.shellAudio.defeat,$manifest.shellAudio.intro)
foreach($entry in $entries){$path=[IO.Path]::GetFullPath((Join-Path $target $entry.path));if([IO.Path]::IsPathRooted($entry.path)-or!$path.StartsWith($target+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or!(Test-Path -LiteralPath $path)){throw 'Invalid portable audio path'};if($entry.contentHash-and(Get-FileHash -LiteralPath $path).Hash-ne$entry.contentHash){throw 'Packaged audio hash mismatch'}}
foreach($required in @('Beatsprint.exe','UnityPlayer.dll','Beatsprint_Data/Managed/Assembly-CSharp.dll','Beatsprint_Data/Managed/CSCore.dll','Formulario.txt','LEEME_PRIMERO.txt','LICENSES_CREDITOS.txt','Licenses/CSCore.txt','Licenses/LiberationSans-OFL.txt')){if(!(Test-Path -LiteralPath (Join-Path $target $required))){throw ('Missing runtime file '+$required)}}
if(Test-Path -LiteralPath (Join-Path $target 'Musica_para_importar')){throw 'Obsolete import pack must not be a new runtime dependency'}
$files=@(Get-ChildItem -LiteralPath $target -Recurse -File)
if($files|Where-Object {$_.FullName-match 'DoNotShip|BackUpThisFolder|CONTEXTO IA|[\\/]profile[\\/]' -or $_.Extension-in@('.docx','.blend','.py','.cs','.csproj','.sln','.log')}){throw 'Internal development data found in distribution'}
$form='https://docs.google.com/forms/d/e/1FAIpQLSeI7yFKEmK4Iv1OXd_pf1GawHjZ26F8Kgvz5x405A4Sy-NXdQ/viewform?usp=dialog'
if(!(Get-Content -LiteralPath (Join-Path $target 'Formulario.txt') -Raw -Encoding utf8).Contains($form)){throw 'Author form URL changed'}
$commit=(git rev-parse HEAD).Trim();$assembly=(Get-FileHash -LiteralPath (Join-Path $target 'Beatsprint_Data/Managed/Assembly-CSharp.dll')).Hash
$info="BEATSPRINT - Windows x64`r`nGenerated: $(Get-Date -Format o)`r`nSource checkpoint: $commit`r`nAssembly SHA256: $assembly`r`nLibrary: 23 songs. Legacy: 15 levels. Release build. Author calibration revision 1 applied; F8 disabled.`r`n"
[IO.File]::WriteAllText((Join-Path $target 'BUILD_INFO.txt'),$info,[Text.UTF8Encoding]::new($false))
$files=@(Get-ChildItem -LiteralPath $target -Recurse -File)
$zipPath=$target+'.zip';$temporary=$target+'.checked.zip'
if((Test-Path -LiteralPath $zipPath)-or(Test-Path -LiteralPath $temporary)){throw 'Existing ZIP retained; choose a new verified package'}
$output=[IO.Compression.ZipFile]::Open($temporary,[IO.Compression.ZipArchiveMode]::Create)
try{foreach($file in $files){$relative=$file.FullName.Substring($target.Length+1).Replace('\','/');$name=(Split-Path $target -Leaf)+'/'+$relative;$compression=if($relative.StartsWith('Content/Audio/')){[IO.Compression.CompressionLevel]::NoCompression}else{[IO.Compression.CompressionLevel]::Optimal};[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($output,$file.FullName,$name,$compression)|Out-Null}}finally{$output.Dispose()}
$archive=[IO.Compression.ZipFile]::OpenRead($temporary)
try{if(@($archive.Entries|Where-Object {$_.Name}).Count-ne$files.Count){throw 'ZIP entry count mismatch'};foreach($file in $files){$name=(Split-Path $target -Leaf)+'/'+$file.FullName.Substring($target.Length+1).Replace('\','/');$entry=$archive.GetEntry($name);if(!$entry-or$entry.Length-ne$file.Length){throw ('ZIP size mismatch '+$name)};$stream=$entry.Open();$sha=[Security.Cryptography.SHA256]::Create();try{$digest=([BitConverter]::ToString($sha.ComputeHash($stream))).Replace('-','');if($digest-ne(Get-FileHash -LiteralPath $file.FullName).Hash){throw ('ZIP content mismatch '+$name)}}finally{$stream.Dispose();$sha.Dispose()}}}finally{$archive.Dispose()}
Move-Item -LiteralPath $temporary -Destination $zipPath
$summary=@("Folder=$folder","ZIP=$zipPath","Files=$($files.Count)","Bytes=$((Get-Item -LiteralPath $zipPath).Length)","ZIP_SHA256=$((Get-FileHash -LiteralPath $zipPath).Hash)","EXE_SHA256=$((Get-FileHash -LiteralPath (Join-Path $target 'Beatsprint.exe')).Hash)","ASSEMBLY_SHA256=$assembly","SourceCommit=$commit")
$summary|Set-Content -LiteralPath 'TestResults/Delivery20261214/FinalPackage.txt' -Encoding utf8
$summary|Write-Output
