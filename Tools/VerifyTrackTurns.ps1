$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
Add-Type -Path @((Join-Path $root 'Assets/_Beatsprint/Scripts/Track/TrackCurve.cs'),(Join-Path $PSScriptRoot 'TrackCurveTests.cs'))
[TrackCurveTests]::Run()
