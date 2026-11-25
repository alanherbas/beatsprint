$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$expressiveRecipe = Get-Content (Join-Path $root 'MusicAwareExpressive.json') -Raw | ConvertFrom-Json
$musicProfile = $expressiveRecipe.musicPlanning.analysisSnapshotJson | ConvertFrom-Json
$highSeconds = @($musicProfile.dynamics.frames | Where-Object { $_.gameplayIntensity -gt .65 }).Count * $musicProfile.analysisIntervalSeconds
$lowSeconds = @($musicProfile.dynamics.frames | Where-Object { $_.gameplayIntensity -lt .25 }).Count * $musicProfile.analysisIntervalSeconds
$comparison = [Collections.Generic.List[string]]::new()
$contrasts=@{}; $highRates=@{}
foreach ($mode in @('BPMOnly','MusicAware','MusicAwareExpressive')) {
 $recipe = Get-Content (Join-Path $root ($mode+'.json')) -Raw | ConvertFrom-Json
 $rows = @($recipe.hazards | ForEach-Object { [Math]::Round($_.distance/$recipe.speed,3) } | Sort-Object -Unique)
 $high=0; $low=0
 foreach ($time in $rows) {
  $index=[Math]::Max(0,[Math]::Min($musicProfile.frames.Count-1,[int][Math]::Floor(($time-$musicProfile.frames[0].time)/$musicProfile.analysisIntervalSeconds)))
  $intensity=$musicProfile.dynamics.frames[$index].gameplayIntensity
  if ($intensity -gt .65) { $high++ }
  if ($intensity -lt .25) { $low++ }
 }
 $comparison.Add(('{0}: rows={1}; highRows={2}; lowRows={3}; highRate={4:F4}/s; lowRate={5:F4}/s; contrast={6:F3}x; commonHighDuration={7:F3}s; commonLowDuration={8:F3}s' -f $mode,$rows.Count,$high,$low,($high/$highSeconds),($low/$lowSeconds),(($high/$highSeconds)/[Math]::Max(.00001,$low/$lowSeconds)),$highSeconds,$lowSeconds))
 $contrasts[$mode]=($high/$highSeconds)/[Math]::Max(.00001,$low/$lowSeconds)
 $highRates[$mode]=$high/$highSeconds
}
if($contrasts['MusicAwareExpressive'] -le $contrasts['MusicAware'] -or $highRates['MusicAwareExpressive'] -le $highRates['MusicAware']) {throw 'Expressive mapping did not improve both high-energy density and high/low contrast.'}
$comparison.Add('PASS expressive mapping improves high-energy density and high/low contrast with a common profile and same seed. Rates include curve exclusions and safe zones; they are not guaranteed pattern quotas.')
$comparison | Set-Content (Join-Path $root 'Comparison.txt') -Encoding UTF8
$comparison
