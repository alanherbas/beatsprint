using UnityEngine;
using Beatsprint.Parkour;
using Beatsprint.Parkour.Generation;
namespace Beatsprint.Game {
[CreateAssetMenu(menuName="Beatsprint/Game/Content")]
public sealed class GameContent : ScriptableObject {
 public LevelCatalog catalog;public ParkourSettings movement;public AdvancedParkourSettings advanced;public Mesh novaMesh;public Material floor,pink,lime,edge,novaGold;public ParkourNovaVisualSettings novaVisual;
 public Appearance[] appearances={new Appearance{id="bunnybot",title="Bunnybot",price=0,color=Color.white},new Appearance{id="bubblegum",title="Bunnybot Bubblegum",price=30,color=new Color(1,.35f,.65f)},new Appearance{id="aero",title="Bunnybot Aero",price=45,color=new Color(.2f,.9f,1)}};
 [Header("Provisional ranks — disabled until design approval")]
 public bool enableDevelopmentRanks;public int styleS=1500,styleA=800,styleB=300;
 public string Rank(int style)=>!enableDevelopmentRanks?"":style>=styleS?"S":style>=styleA?"A":style>=styleB?"B":"C";
}
[System.Serializable]public sealed class Appearance {public string id,title;public int price;public Color color;public bool soon;}
}
