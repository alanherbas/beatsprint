using System;using UnityEditor;using UnityEngine;
namespace Beatsprint.Editor {
public static class ClosureQuality {
 public static void Configure(){
  var data=new SerializedObject(Unsupported.GetSerializedAssetInterfaceSingleton("QualitySettings"));var profiles=data.FindProperty("m_QualitySettings");
  if(profiles.arraySize==2&&profiles.GetArrayElementAtIndex(1).FindPropertyRelative("name").stringValue=="PC"){
   // Preserve Mobile and clone the existing PC pipeline; Windows strips Mobile,
   // leaving precisely Low/Medium/High/Ultra with indices 0..3 in the player.
   profiles.GetArrayElementAtIndex(1).FindPropertyRelative("name").stringValue="Low";
   foreach(string name in new[]{"Medium","High","Ultra"}){profiles.InsertArrayElementAtIndex(profiles.arraySize);profiles.GetArrayElementAtIndex(profiles.arraySize-1).FindPropertyRelative("name").stringValue=name;}
   for(int i=1;i<=4;i++){var p=profiles.GetArrayElementAtIndex(i);p.FindPropertyRelative("shadowDistance").floatValue=new[]{0,20,35,55,75}[i];p.FindPropertyRelative("shadows").intValue=i==1?0:2;p.FindPropertyRelative("pixelLightCount").intValue=i==1?1:i==2?2:i==3?4:8;}
   var defaults=data.FindProperty("m_PerPlatformDefaultQuality");bool found=false;var item=defaults.Copy();var end=defaults.GetEndProperty();while(item.Next(true)&&!SerializedProperty.EqualContents(item,end)){if(item.propertyType==SerializedPropertyType.String&&item.stringValue=="Standalone"){var value=item.Copy();if(value.Next(false)&&value.propertyType==SerializedPropertyType.Integer){value.intValue=3;found=true;break;}}}if(!found)Debug.LogWarning("Standalone default retained; persisted game options select High on first run.");data.FindProperty("m_CurrentQuality").intValue=3;data.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.SaveAssets();
  }
 }
}
}
