using System.Collections.Generic;using UnityEngine;using UnityEngine.Rendering;
namespace Beatsprint.Game {
// Cached owned copies: world effects must not inherit the UI/QA Always depth mode.
public sealed class WorldDepthBinding:MonoBehaviour {
 readonly Dictionary<Material,Material> copies=new Dictionary<Material,Material>();
 void Start(){foreach(var line in GetComponentsInChildren<LineRenderer>(true)){var source=line.sharedMaterial;if(!source||!source.HasProperty("_ZTest")||source.GetFloat("_ZTest")!=(float)CompareFunction.Always)continue;if(!copies.TryGetValue(source,out var copy)){copy=new Material(source){name=source.name+" (world depth)"};copy.SetFloat("_ZTest",(float)CompareFunction.LessEqual);copies.Add(source,copy);}line.sharedMaterial=copy;}}
 void OnDestroy(){foreach(var copy in copies.Values)if(copy)Destroy(copy);}
}
}
