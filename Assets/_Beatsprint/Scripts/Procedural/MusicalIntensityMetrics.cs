using System;
using System.Linq;
using System.Text;
namespace Beatsprint {
public static class MusicalIntensityMetrics {
 public static double[] Rows(ProceduralRecipe r)=>r.hazards.Select(h=>Math.Round(h.distance/r.speed,3)).Distinct().OrderBy(t=>t).ToArray();
 public static double Gap(double[] rows,double start,double end) {double last=start,max=0;foreach(double t in rows) if(t>=start && t<end) {max=Math.Max(max,t-last);last=t;}return Math.Max(max,end-last);}
 public static string Report(MusicAnalysisProfile p,ProceduralRecipe r) {
  var s=new StringBuilder();
  foreach(string key in new[]{"rms","energy","bass","mid","treble","flux"}) {
   float[] values=p.frames.Select(f=>key=="rms"?f.rms:key=="energy"?f.energy:key=="bass"?f.bass:key=="mid"?f.mid:key=="treble"?f.treble:f.flux).ToArray();
   s.AppendLine($"{key}: min={values.Min():F6}; P10={MusicDynamicsAnalysis.Percentile(values,10):F6}; P50={MusicDynamicsAnalysis.Percentile(values,50):F6}; P90={MusicDynamicsAnalysis.Percentile(values,90):F6}; max={values.Max():F6}");
  }
  if(p.dynamics!=null) {var v=p.dynamics.frames.Select(f=>f.gameplayIntensity).ToArray();s.AppendLine($"Expressive: P10={MusicDynamicsAnalysis.Percentile(v,10):F3}; P50={MusicDynamicsAnalysis.Percentile(v,50):F3}; P90={MusicDynamicsAnalysis.Percentile(v,90):F3}; floor%={100f*v.Count(x=>x<.02f)/v.Length:F2}; saturated%={100f*v.Count(x=>x>.98f)/v.Length:F2}");if(MusicDynamicsAnalysis.Percentile(v,90)-MusicDynamicsAnalysis.Percentile(v,10)<.2) s.AppendLine("WARNING expressive intensity is too flat.");}
  s.AppendLine($"Onsets={p.onsets.Length}; impacts={p.impacts.Length}; profile={p.fingerprint}; generation v{r.version}; mode={r.musicPlanning?.requestedMode}; usedAnalysis={r.musicPlanning?.usedAnalysis}; fallback={r.musicPlanning?.fallbackReason}");
  if(r.musicPlanning==null || !r.musicPlanning.usedAnalysis) s.AppendLine("WARNING actual saved recipe uses BPMOnly, not audio analysis. Check selected mode and fallback reason.");
  if(r.challenges!=null && r.challenges.requested>0 && r.challenges.placed<r.challenges.requested*.5) s.AppendLine("WARNING many attempted slots were excluded: inspect curve/reaction/flight counters. Retried slots are not independent requested challenges; valid safety certificates do not guarantee target pressure.");
  var rows=Rows(r);s.AppendLine($"Objects={r.hazards.Length}; distinct challenge rows={rows.Length}; NOVAS={r.novas.Length}; row rate={rows.Length/r.duration:F3}/s; max gap incl curve/safe zones={Gap(rows,0,r.duration):F3}s; hurdle removed={r.hurdleAlignment?.removedHurdles}; shifted={r.hurdleAlignment?.shiftedRows}; attempts={r.generationAttempts}; certificate repairs before acceptance={r.repairDiagnostics?.Length??0}");
  if(r.challenges!=null) s.AppendLine($"Requested slots={r.challenges.requested}; placed={r.challenges.placed}; repaired substitutions={r.challenges.repaired}; curve exclusions={r.challenges.curveRejected}; spacing exclusions={r.challenges.spacingRejected}; flight/lane exclusions={r.challenges.physicsRejected}; required jumps={r.challenges.opportunities.Count(o=>o.requiresJump)}; dodge gates={r.challenges.opportunities.Count(o=>!o.requiresJump)}. {r.challenges.message}");
  if(r.repairDiagnostics!=null) foreach(var item in r.repairDiagnostics.TakeLast(8)) s.AppendLine("Prior candidate: "+item);
  foreach(var section in p.sections) {
   double start=section.start,end=Math.Min(section.end,r.duration);if(end<=start) continue;
   var frames=p.frames.Where(f=>f.time>=start&&f.time<end).ToArray();var plan=r.musicPlanning?.windows?.Where(w=>w.time>=start&&w.time<end).ToArray();
   int count=rows.Count(t=>t>=start&&t<end);double gap=Gap(rows,start,end);
   s.AppendLine($"Achieved pressure for this section (rows/beat, clamped 0..1)={Math.Min(1,count*60/r.bpm/(end-start)):F3}");
   var points=r.challenges?.opportunities.Where(o=>o.time>=start&&o.time<end).ToArray();
   var audit=r.challenges?.attempts?.Where(a=>a.time>=start&&a.time<end).ToArray();
   if(audit!=null && audit.Length>0) {
    int rejected=audit.Count(a=>(int)a.result<=(int)ChallengeAttemptResult.FlightOrLaneExcluded),repaired=audit.Count(a=>a.result==ChallengeAttemptResult.SubstitutedDodge);
    double budget=plan==null?0:plan.Sum(w=>w.challengesPer8Beats*Math.Max(0,Math.Min(end,w.end)-Math.Max(start,w.time))/(8*60/r.bpm));
    s.AppendLine($"Section audit: opportunity budget={budget:F2}; attempted slots incl retries={audit.Length}; excluded={rejected}; substitutions={repaired}; shortfall vs budget={Math.Max(0,budget-count):F2}. Curve={audit.Count(a=>a.result==ChallengeAttemptResult.CurveExcluded)}, reaction={audit.Count(a=>a.result==ChallengeAttemptResult.ReactionExcluded)}, flight/lane={audit.Count(a=>a.result==ChallengeAttemptResult.FlightOrLaneExcluded)}.");
   }
   s.AppendLine($"{section.kind} {start:F2}..{end:F2}s confidence={section.confidence:F2}: energy={frames.Select(f=>f.energy).DefaultIfEmpty().Average():F3}; musicalIntensity={plan?.Select(w=>w.musicalIntensity).DefaultIfEmpty().Average():F3}; desired={plan?.Select(w=>w.targetIntensity).DefaultIfEmpty().Average():F3}; requestedDensity={plan?.Select(w=>w.obstacleDensity).DefaultIfEmpty().Average():F3}; target/8beats={plan?.Select(w=>w.challengesPer8Beats).DefaultIfEmpty().Average():F2}; actualRows={count}; actual/8beats={count*8*60/r.bpm/(end-start):F2}; maxGap={gap:F2}s; NOVAS={r.novas.Count(n=>n.distance/r.speed>=start&&n.distance/r.speed<end)}; jump/dodge={points?.Count(o=>o.requiresJump)??0}/{points?.Count(o=>!o.requiresJump)??0}");
   if((section.kind==MusicSectionKind.HighEnergy || section.kind==MusicSectionKind.Impact) && gap>4*60/r.bpm) s.AppendLine("WARNING high-energy gap exceeds 4 beats; inspect curve exclusions, reaction limits and rejection counters. Targets are not certified quotas.");
  }
  return s.ToString();
 }
}
}
