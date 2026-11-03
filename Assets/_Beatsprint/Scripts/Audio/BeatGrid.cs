using System;
namespace Beatsprint {
// Pure absolute-time beat math: no Unity frame clock, world axes or gameplay dependency.
public static class BeatGrid {
 public static long Index(double seconds, double bpm, double offset) { return
     (long)Math.Floor((seconds - offset) * bpm / 60.0); }
 public static double Phase(double seconds, double bpm, double offset) {
  double beat = (seconds - offset) * bpm / 60.0;
  return beat - Math.Floor(beat);
 }
 public static long FirstAtOrAfter(double seconds, double bpm, double offset) { return
     Math.Max(0, (long)Math.Ceiling((seconds - offset) * bpm / 60.0 - 1e-9)); }
}}
