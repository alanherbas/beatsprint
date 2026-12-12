using System;
using System.IO;
using System.Text;
namespace Beatsprint.Game {
public sealed class LocalSongMetadata {
 public string title,artist="Artista desconocido";public byte[] cover;
 public static LocalSongMetadata Read(string path){var info=new LocalSongMetadata{title=Path.GetFileNameWithoutExtension(path)};using(var reader=new BinaryReader(File.OpenRead(path))){int count=(int)Math.Min(reader.BaseStream.Length,2*1024*1024);byte[] bytes=reader.ReadBytes(count);if(bytes.Length<10)return info;
  if(bytes[0]=='I'&&bytes[1]=='D'&&bytes[2]=='3'){bool v4=bytes[3]==4;int end=Math.Min(bytes.Length,10+Sync(bytes,6));for(int p=10;p+10<=end;){string id=Encoding.ASCII.GetString(bytes,p,4);int n=v4?Sync(bytes,p+4):Big(bytes,p+4);p+=10;if(n<=0||n>end-p)break;if(id=="TIT2")info.title=Text(bytes,p,n);if(id=="TPE1")info.artist=Text(bytes,p,n);if(id=="APIC"){int image=FindImage(bytes,p,n);if(image>=0){info.cover=new byte[p+n-image];Buffer.BlockCopy(bytes,image,info.cover,0,info.cover.Length);}}p+=n;}}
  else if(bytes[0]=='f'&&bytes[1]=='L'&&bytes[2]=='a'&&bytes[3]=='C'){for(int p=4;p+4<=bytes.Length;){int type=bytes[p]&127,n=bytes[p+1]<<16|bytes[p+2]<<8|bytes[p+3];p+=4;if(n<0||n>bytes.Length-p)break;if(type==4)Comments(info,bytes,p,n);if(type==6){int image=FindImage(bytes,p,n);if(image>=0){info.cover=new byte[p+n-image];Buffer.BlockCopy(bytes,image,info.cover,0,info.cover.Length);}}p+=n;}}
  else if(Encoding.ASCII.GetString(bytes,0,4)=="RIFF"){for(int p=12;p+8<=bytes.Length;){string id=Encoding.ASCII.GetString(bytes,p,4);int n=BitConverter.ToInt32(bytes,p+4);p+=8;if(n<0||n>bytes.Length-p)break;if(id=="LIST"&&n>=4&&Encoding.ASCII.GetString(bytes,p,4)=="INFO"){int end=p+n;for(int q=p+4;q+8<=end;){string tag=Encoding.ASCII.GetString(bytes,q,4);int length=BitConverter.ToInt32(bytes,q+4);q+=8;if(length<0||length>end-q)break;string value=Encoding.UTF8.GetString(bytes,q,length).TrimEnd('\0');if(tag=="INAM")info.title=value;if(tag=="IART")info.artist=value;q+=length+(length&1);}}p+=n+(n&1);}}
  else if(bytes.Length>=12&&Encoding.ASCII.GetString(bytes,4,4)=="ftyp"){int budget=2*1024*1024,atoms=0;ReadMp4(info,reader,0,reader.BaseStream.Length,0,null,ref budget,ref atoms);}
  else {for(int p=0;p+7<bytes.Length;p++)if(bytes[p]==3&&Encoding.ASCII.GetString(bytes,p+1,6)=="vorbis"){Comments(info,bytes,p+7,bytes.Length-p-7);break;}}
 }if(string.IsNullOrWhiteSpace(info.title))info.title=Path.GetFileNameWithoutExtension(path);if(string.IsNullOrWhiteSpace(info.artist))info.artist="Artista desconocido";return info;}
 static void Comments(LocalSongMetadata info,byte[] b,int p,int length){int end=p+length;if(p+4>end)return;int vendor=BitConverter.ToInt32(b,p);p+=4;if(vendor<0||vendor>end-p-4)return;p+=vendor;int count=BitConverter.ToInt32(b,p);p+=4;for(int i=0;i<Math.Min(count,4096)&&p+4<=end;i++){int n=BitConverter.ToInt32(b,p);p+=4;if(n<0||n>end-p)return;string text=Encoding.UTF8.GetString(b,p,n);p+=n;int split=text.IndexOf('=');if(split<0)continue;string key=text.Substring(0,split);if(key.Equals("TITLE",StringComparison.OrdinalIgnoreCase))info.title=text.Substring(split+1);if(key.Equals("ARTIST",StringComparison.OrdinalIgnoreCase))info.artist=text.Substring(split+1);}}
 static uint ReadBig(BinaryReader r){var b=r.ReadBytes(4);return b.Length==4?(uint)(b[0]<<24|b[1]<<16|b[2]<<8|b[3]):0;}
 // Walk atom headers with seeks: moov/cover may be after a large mdat. Never read
 // the audio payload or scan it for accidental JPEG signatures. Bounded depth/data.
 static void ReadMp4(LocalSongMetadata info,BinaryReader r,long start,long end,int depth,string item,ref int budget,ref int atoms){
  if(depth>8||budget<=0)return;for(long p=start;p<=end-8&&atoms++<8192;){r.BaseStream.Position=p;long size=ReadBig(r);byte[] tag=r.ReadBytes(4);string type=Encoding.GetEncoding(28591).GetString(tag);long header=8;if(size==1){ulong high=ReadBig(r),low=ReadBig(r);ulong wide=high<<32|low;if(wide>long.MaxValue)return;size=(long)wide;header=16;}else if(size==0)size=end-p;if(size<header||size>end-p)return;long data=p+header,next=p+size;
   bool field=type=="©nam"||type=="©ART"||type=="aART"||type=="covr";
   if(type=="moov"||type=="udta"||type=="ilst"||type=="meta"||field){long child=data+(type=="meta"?4:0);if(child<=next)ReadMp4(info,r,child,next,depth+1,field?type:item,ref budget,ref atoms);}
   else if(type=="data"&&item!=null&&size-header>=8){long count=size-header-8;if(count>0&&count<=budget){r.BaseStream.Position=data+8;var bytes=r.ReadBytes((int)count);budget-=bytes.Length;if(item=="covr"){if(FindImage(bytes,0,bytes.Length)==0)info.cover=bytes;}else{string text=Encoding.UTF8.GetString(bytes).Trim('\0',' ');if(item=="©nam")info.title=text;else if(item=="©ART"||string.IsNullOrWhiteSpace(info.artist)||info.artist=="Artista desconocido")info.artist=text;}}}
   p=next;
  }
 }
 static int FindImage(byte[] b,int p,int n){for(int i=p;i<p+n-4;i++)if(b[i]==255&&b[i+1]==216||b[i]==137&&b[i+1]==80&&b[i+2]==78&&b[i+3]==71)return i;return -1;}
 static int Sync(byte[] b,int p)=>(b[p]&127)<<21|(b[p+1]&127)<<14|(b[p+2]&127)<<7|b[p+3]&127;
 static int Big(byte[] b,int p)=>(b[p]<<24)|(b[p+1]<<16)|(b[p+2]<<8)|b[p+3];
 static string Text(byte[] b,int p,int n){if(n<2)return "";int encoding=b[p++];n--;return (encoding==1?Encoding.Unicode:encoding==2?Encoding.BigEndianUnicode:encoding==3?Encoding.UTF8:Encoding.GetEncoding(28591)).GetString(b,p,n).Trim('\0','\uFEFF',' ');}
}
}
