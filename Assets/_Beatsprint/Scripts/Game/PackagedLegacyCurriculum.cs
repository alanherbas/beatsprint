using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
// Extends the old short preview curriculum only for the author's new full-song catalog.
// Existing level assets, seeds and historical recipes are not rewritten.
public static class PackagedLegacyCurriculum {
 public const string Version="packaged-legacy-curriculum-v1";
 public static bool Includes(int level,ParkourModuleKind kind){switch(kind){
  case ParkourModuleKind.PrecisionPlatformChain:case ParkourModuleKind.RooftopTransfer:return level>=1;
  case ParkourModuleKind.SquareStaircaseRight:case ParkourModuleKind.VerticalDescent:return level>=2;
  case ParkourModuleKind.SquareStaircaseLeft:return level>=3;
  case ParkourModuleKind.TowerAscent:return level>=4;
  case ParkourModuleKind.MultilevelStructure:return level>=5;
  case ParkourModuleKind.SquareSpiral:return level>=6;
  case ParkourModuleKind.VerticalBranch:return level>=8;
  case ParkourModuleKind.PrecisionGauntlet:return level>=10;
  case ParkourModuleKind.CombinedVerticalParkour:return level>=12;
  default:return false;
 }}
}
}
