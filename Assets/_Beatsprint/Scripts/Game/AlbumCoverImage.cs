using System.IO;
using UnityEngine;
using UnityEngine.UI;
namespace Beatsprint.Game {
// Optional real artwork only. Each view owns and releases its decoded texture.
public sealed class AlbumCoverImage : MonoBehaviour {
 Texture2D texture; Sprite sprite;
 public static bool Draw(Transform parent,string path,bool embedded,float x,float y,float size){
  if(string.IsNullOrEmpty(path)||!File.Exists(path))return false;
  byte[] bytes;
  try{if(!embedded&&new FileInfo(path).Length>2*1024*1024)return false;bytes=embedded?LocalSongMetadata.Read(path).cover:File.ReadAllBytes(path);}catch(IOException){return false;}catch(System.UnauthorizedAccessException){return false;}
  if(!MainMenuUI.SmallPicture(bytes))return false;
  var texture=new Texture2D(2,2);if(!texture.LoadImage(bytes,true)){Destroy(texture);return false;}
  var frame=GameUI.Rect(parent,"Real album cover",x,y,size,size);
  var owner=frame.gameObject.AddComponent<AlbumCoverImage>();owner.texture=texture;owner.sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f));
  var mask=frame.gameObject.AddComponent<Image>();mask.sprite=GameUI.RoundedSprite;mask.type=Image.Type.Sliced;mask.raycastTarget=false;frame.gameObject.AddComponent<Mask>();
  var image=GameUI.Rect(frame,"Artwork",0,0,size,size).gameObject.AddComponent<Image>();image.sprite=owner.sprite;image.preserveAspect=true;image.raycastTarget=false;return true;
 }
 public static string PackagedPath(int number){var entry=DemoPackage.Entry(number);if(string.IsNullOrEmpty(entry?.coverPath))return null;try{return DemoPackage.Resolve(entry.coverPath);}catch(IOException){return null;}}
 void OnDestroy(){if(sprite)Destroy(sprite);if(texture)Destroy(texture);}
}
}
