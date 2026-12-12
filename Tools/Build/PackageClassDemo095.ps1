param([Parameter(Mandatory=$true)][string]$Configuration,[Parameter(Mandatory=$true)][string]$BuildDirectory,[Parameter(Mandatory=$true)][string]$Destination,[switch]$CreateZip)
$ErrorActionPreference='Stop'
$config=Get-Content -LiteralPath $Configuration -Raw -Encoding UTF8 | ConvertFrom-Json
$build=[IO.Path]::GetFullPath($BuildDirectory)
$target=[IO.Path]::GetFullPath($Destination)
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$buildsRoot=[IO.Path]::GetFullPath((Join-Path $projectRoot 'Builds'))+[IO.Path]::DirectorySeparatorChar
if(!$target.StartsWith($buildsRoot,[StringComparison]::OrdinalIgnoreCase) -or !$build.StartsWith($buildsRoot,[StringComparison]::OrdinalIgnoreCase)){throw 'Builds and packages must stay inside the Beatsprint project Builds folder.'}
if(Test-Path -LiteralPath $target){throw 'Choose a new destination; existing packages are never overwritten.'}
if(!(Test-Path -LiteralPath (Join-Path $build 'Beatsprint.exe'))){throw 'Windows build missing.'}
if($config.preload.Count -ne 3 -or $config.import.Count -ne 2){throw 'Exactly three preload and two import tracks required.'}
if(!$config.formUrl.StartsWith('https://')){throw 'Actual HTTPS form URL required.'}
foreach($track in @($config.preload)+@($config.import)+@($config.legacy)){if(!(Test-Path -LiteralPath $track.source -PathType Leaf)){throw 'An input audio file is missing.'}}
New-Item -ItemType Directory -Path $target | Out-Null
# Copy runtime payload, never the project, test profiles, GDD or internal reports.
foreach($item in Get-ChildItem -LiteralPath $build){if($item.Name -match 'BackUpThisFolder|BurstDebugInformation|\.pdb$'){continue};Copy-Item -LiteralPath $item.FullName -Destination $target -Recurse}
foreach($folder in @('DemoContent/Preloaded','DemoContent/Legacy','Musica_para_importar')){New-Item -ItemType Directory -Force -Path (Join-Path $target $folder) | Out-Null}
$fontLicense=Join-Path $PSScriptRoot '../../Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt'
if(Test-Path -LiteralPath $fontLicense){Copy-Item -LiteralPath $fontLicense -Destination (Join-Path $target 'Licenses/LiberationSans-OFL.txt')}
$songs=@();$n=0
foreach($track in $config.preload){$n++;$relative='DemoContent/Preloaded/'+$n.ToString('00')+[IO.Path]::GetExtension($track.source).ToLowerInvariant();Copy-Item -LiteralPath $track.source -Destination (Join-Path $target $relative);$songs+=@{id='demo095-'+$n;title=$track.title;artist=$track.artist;path=$relative;bpm=[float]$track.bpm;offset=0;seed=9500+$n;manualBpm=$true;bpmSource='Manual';analysisState='Ready';duration=0}}
$n=0;foreach($track in $config.import){$n++;$filename=[IO.Path]::GetFileName($track.source);Copy-Item -LiteralPath $track.source -Destination (Join-Path $target ('Musica_para_importar/'+$filename))}
$legacy='DemoContent/Legacy/Freak It'+[IO.Path]::GetExtension($config.legacy.source).ToLowerInvariant();Copy-Item -LiteralPath $config.legacy.source -Destination (Join-Path $target $legacy)
$manifest=@{version=1;packageId='class-095';songs=$songs;legacyPath=$legacy;legacyBpm=134}
$utf8=New-Object Text.UTF8Encoding($false)
[IO.File]::WriteAllText((Join-Path $target 'DemoContent/manifest.json'),($manifest|ConvertTo-Json -Depth 8),$utf8)
[IO.File]::WriteAllText((Join-Path $target 'Formulario.txt'),($config.formTitle+"`r`n`r`n¡Gracias por probar Beatsprint! Después de jugar, comparte tu experiencia en esta encuesta:`r`n`r`n"+$config.formUrl+"`r`n"),$utf8)
$readme=@'
BEATSPRINT — DEMO DE CLASE 09.5

Extrae TODO el ZIP en una carpeta y ejecuta Beatsprint.exe. Windows 64 bits; no necesitas Unity. Conserva el EXE, su carpeta Data, DLLs y DemoContent juntos. No ejecutes dentro del ZIP.

CONTROLES
WASD: moverse. Ratón: cámara. Shift: sprint. Espacio: salto corto; mantenlo para salto largo. Ctrl/C: agacharse/deslizarse. E: agarrar tirolina cerca de un extremo. Espacio: soltar tirolina. ESC: pausar/liberar cursor y continuar desde pausa. Los pop-ups del Tutorial explican las demás acciones.

MODOS
Selecciona Tutorial, Legacy, Práctica o Mi música y pulsa Jugar. El Tutorial es continuo y desbloquea Legacy 01. Legacy 02–15: próximamente. Práctica permite ajustar duración y persecución. Mi música incluye CSIRAC (145 BPM), anthems (150 BPM) y BEAT UP CHANEL$ (134 BPM). Los BPM son ajustes manuales del autor de la demo, no resultados garantizados del detector.

IMPORTAR
En Mi música > Añadir canción, abre uno de los dos archivos en Musica_para_importar. También puedes Añadir carpeta eligiendo esa carpeta. Estas dos canciones no están precargadas. La cola puede continuar mientras juegas y Cancelar conserva lo ya completado. Los originales no se borran. Puedes editar BPM o usar Marcar ritmo.

REINTENTOS
Una muerte normal restaura el checkpoint y su tiempo musical. La cuenta inicial/reintento no consume canción. El final musical permite cinco segundos adicionales; agotarlos exige reiniciar desde el comienzo. ESC abre pausa y Opciones.

ENCUESTA Y ERRORES
Abre Formulario.txt y copia su enlace al navegador. Si detectas un fallo, describe modo, canción, acción y lo esperado; si puedes, adjunta una captura. El juego no envía respuestas automáticamente.

Esta es una versión en desarrollo: personaje, interfaz, arte y contenido Legacy son provisionales. Extrae de nuevo el ZIP si falta un archivo. El progreso se guarda localmente en el perfil de demo de AppData/LocalLow; no usa el perfil de desarrollo. No hace falta borrar guardados para jugar.
'@
[IO.File]::WriteAllText((Join-Path $target 'LEEME_PRIMERO.txt'),$readme,$utf8)
$credits=@'
BEATSPRINT — CRÉDITOS Y LICENCIAS
Desarrollo y diseño: Alan Herbas.
Personaje y arte de prototipo: elementos provisionales de Beatsprint/Unity.

Música incluida para esta prueba, seleccionada por el autor:
CSIRAC e iPod Touch — Ninajirachi.
anthems — Charli XCX.
BEAT UP CHANEL$ — Slayyyter.
Unlock it (Lock It), feat. Kim Petras and Jay Park — Charli XCX.
Freak It — Kim Petras.
Las canciones conservan sus autores y titulares originales; no son composiciones de Beatsprint.

Motor: Unity/URP; componentes redistribuidos por su proceso de build.
CSCore: Microsoft Public License (Ms-PL), texto en Licenses/CSCore.txt.
Liberation Sans: SIL Open Font License, texto en Licenses/LiberationSans-OFL.txt.
SFX provisionales originales del proyecto. El paquete conserva los avisos de terceros suministrados con el runtime.
'@
[IO.File]::WriteAllText((Join-Path $target 'LICENSES_CREDITOS.txt'),$credits,$utf8)
if($CreateZip){Add-Type -AssemblyName System.IO.Compression.FileSystem;[IO.Compression.ZipFile]::CreateFromDirectory($target,$target+'.zip',[IO.Compression.CompressionLevel]::Optimal,$true)}
Write-Output $target
