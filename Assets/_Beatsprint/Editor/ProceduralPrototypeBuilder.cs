using UnityEditor;
namespace Beatsprint.Editor {
public static class ProceduralPrototypeBuilder {
 [MenuItem("Tools/Beatsprint/Phase 04.1/Generate Same Seed")]
 public static void SameSeed() { ProceduralLevelBaker.Generate(); }
 [MenuItem("Tools/Beatsprint/Phase 04.1/Generate New Seed")]
 public static void NewSeed() { ProceduralLevelBaker.Generate(true); }
}
}
