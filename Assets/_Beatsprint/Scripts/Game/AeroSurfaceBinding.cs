using System.Collections.Generic;using UnityEngine;
namespace Beatsprint.Game {
// Runtime material substitution only; source assets, renderer transforms and colliders remain intact.
// Theme updates run first; musical MPBs are applied afterwards at order 350.
[DefaultExecutionOrder(300)]public sealed class AeroSurfaceBinding:MonoBehaviour {
 readonly List<Material> owned=new List<Material>();
 readonly List<Material> sources=new List<Material>();
 public static void Apply(GameObject root){var shader=Resources.Load<Shader>("AeroSurface");if(!shader||!shader.isSupported){Debug.LogWarning("Aero surface shader unavailable; retaining existing URP surfaces.");return;}var binding=root.AddComponent<AeroSurfaceBinding>();var cache=new Dictionary<Material,Material>();
  foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>()){if(renderer.name.Length<2||renderer.name[0]!='M'||!char.IsDigit(renderer.name[1])||!renderer.GetComponent<BoxCollider>())continue;var source=renderer.sharedMaterial;if(!source||!source.HasProperty("_BaseColor")||!source.HasProperty("_EmissionColor"))continue;if(!cache.TryGetValue(source,out var surface)){surface=new Material(source){name=source.name+" Aero finish",shader=shader,enableInstancing=true};surface.SetFloat("_Smoothness",.7f);surface.SetFloat("_Metallic",.18f);cache[source]=surface;binding.owned.Add(surface);binding.sources.Add(source);}renderer.sharedMaterial=surface;}
 }
 void LateUpdate(){for(int i=0;i<owned.Count;i++)if(owned[i]&&sources[i]){owned[i].SetColor("_BaseColor",sources[i].GetColor("_BaseColor"));owned[i].SetColor("_EmissionColor",sources[i].GetColor("_EmissionColor"));}}
 void OnDestroy(){foreach(var mat in owned)if(mat)Destroy(mat);}
}
}
