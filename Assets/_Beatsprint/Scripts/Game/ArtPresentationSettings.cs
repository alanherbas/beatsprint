using UnityEngine;
namespace Beatsprint.Game {
[CreateAssetMenu(menuName="Beatsprint/Art/Presentation")]
public sealed class ArtPresentationSettings:ScriptableObject {
 [Header("Menu and accessibility")][Range(40,200)]public float menuBpm=134;
 [Range(0,1)]public float visualIntensity=.75f;public bool reducedFlashes;
 [Header("Previews")][Range(.1f,1)]public float previewDebounce=.28f;
 [Range(.1f,1)]public float previewFade=.3f;[Range(.1f,.8f)]public float previewStartFraction=.42f;
 [Range(5,20)]public float previewSeconds=18;
 [Header("Initial level reveal")][Range(0,4)]public float introSeconds=2.6f;
 [Header("World decor budgets")][Range(8,96)]public int decorStations=48;
 [Range(30,160)]public float decorDistance=85;
 static ArtPresentationSettings cached;public static ArtPresentationSettings Current {get {if(!cached)cached=Resources.Load<ArtPresentationSettings>("ArtPresentation");if(!cached){cached=CreateInstance<ArtPresentationSettings>();cached.hideFlags=HideFlags.HideAndDontSave;}return cached;}}
}
}
