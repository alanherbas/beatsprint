using System;
using System.IO;
using UnityEngine;
namespace Beatsprint.Game {
public sealed partial class MainMenuUI {
 Texture2D coverTexture;Sprite coverSprite;
 void ReleaseCover(){if(coverSprite)Destroy(coverSprite);if(coverTexture)Destroy(coverTexture);coverSprite=null;coverTexture=null;}
 void OnDestroy(){ReleaseCover();}
 bool TryCover(LocalSong song){var packaged=DemoPackage.CoverFor(song);if(!string.IsNullOrEmpty(packaged)&&AlbumCoverImage.Draw(page,packaged,false,825,225,330))return true;if(!File.Exists(song.path))return false;byte[] bytes;try{bytes=LocalSongMetadata.Read(song.path).cover;}catch(IOException){return false;}if(!SmallPicture(bytes))return false;coverTexture=new Texture2D(2,2);if(!coverTexture.LoadImage(bytes,true)){ReleaseCover();return false;}coverSprite=Sprite.Create(coverTexture,new Rect(0,0,coverTexture.width,coverTexture.height),new Vector2(.5f,.5f));var frame=GameUI.Rect(page,"Album cover mask",825,225,330,330);var maskImage=frame.gameObject.AddComponent<UnityEngine.UI.Image>();maskImage.sprite=GameUI.RoundedSprite;maskImage.type=UnityEngine.UI.Image.Type.Sliced;maskImage.pixelsPerUnitMultiplier=.38f;maskImage.raycastTarget=false;frame.gameObject.AddComponent<UnityEngine.UI.Mask>();var image=GameUI.Rect(frame,"Album cover",0,0,330,330).gameObject.AddComponent<UnityEngine.UI.Image>();image.sprite=coverSprite;image.preserveAspect=true;image.raycastTarget=false;return true;}
 internal static bool SmallPicture(byte[] bytes){if(bytes==null||bytes.Length<24||bytes.Length>2*1024*1024)return false;if(bytes[0]==137&&bytes[1]==80){int w=Big(bytes,16),h=Big(bytes,20);return w>0&&h>0&&w<=2048&&h<=2048;}if(bytes[0]!=255||bytes[1]!=216)return false;for(int p=2;p+9<bytes.Length;){if(bytes[p++]!=255)return false;int marker=bytes[p++];if(marker==216||marker==217)continue;int length=bytes[p]<<8|bytes[p+1];if(length<2||length>bytes.Length-p)return false;if(marker==192||marker==193||marker==194){int h=bytes[p+3]<<8|bytes[p+4],w=bytes[p+5]<<8|bytes[p+6];return w>0&&h>0&&w<=2048&&h<=2048;}p+=length;}return false;}
 static int Big(byte[] b,int p)=>(b[p]<<24)|(b[p+1]<<16)|(b[p+2]<<8)|b[p+3];
}
}
