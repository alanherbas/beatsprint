using UnityEngine;
namespace Beatsprint {
[DisallowMultipleComponent]
public sealed class VisualDecorationSet : MonoBehaviour {
 [SerializeField] GameObject[] decorations;
 [SerializeField,Range(0,24)] int visibleCount=14;
 int applied=-1;
 public int AvailableCount=>decorations==null?0:decorations.Length;
 public void Configure(GameObject[] items,int count) {decorations=items;visibleCount=count;Apply();}
 void OnEnable() {applied=-1;Apply();}
 void OnValidate() {visibleCount=Mathf.Clamp(visibleCount,0,24);applied=-1;}
 void Update() {if(applied!=visibleCount) Apply();}
 [ContextMenu("Apply Decoration Budget")]
 public void Apply() {
  if(decorations==null) return;
  applied=visibleCount;
  int count=Mathf.Min(decorations.Length,Mathf.Clamp(visibleCount,0,24));
  for(int i=0;i<decorations.Length;i++) if(decorations[i]) {
   bool visible=false;
   for(int k=0;k<count;k++) if(i==Mathf.RoundToInt(k*(decorations.Length-1f)/Mathf.Max(1,count-1))) {visible=true;break;}
   decorations[i].SetActive(visible);
  }
 }
}}
