using System;using UnityEngine;using UnityEngine.UI;using UnityEngine.EventSystems;
namespace Beatsprint.Game {
public sealed class PlaylistDragHandle:MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler {
 RecycledMusicList list;RectTransform row;int index,target;Action<int,int> commit;bool dragging;Vector2 origin;
 public static void Bind(RectTransform row,RecycledMusicList list,int index,Action<int,int> commit){var handle=row.Find("Playlist drag handle");if(!handle){var rect=GameUI.Rect(row,"Playlist drag handle",0,0,36,list.RowHeight-8);var image=rect.gameObject.AddComponent<Image>();image.color=new Color(.82f,.94f,1);for(int i=0;i<3;i++){var line=GameUI.Rect(rect,"Grip line",8,25+i*7,20,3).gameObject.AddComponent<Image>();line.color=GameUI.Ink;line.raycastTarget=false;}handle=rect;handle.gameObject.AddComponent<PlaylistDragHandle>();}var drag=handle.GetComponent<PlaylistDragHandle>();if(drag.dragging)return;drag.row=row;drag.list=list;drag.index=index;drag.commit=commit;}
 public void OnBeginDrag(PointerEventData e){dragging=true;target=index;origin=row.anchoredPosition;row.localScale=Vector3.one*1.025f;row.SetAsLastSibling();list.Scroll.StopMovement();}
 public void OnDrag(PointerEventData e){if(!dragging)return;RectTransformUtility.ScreenPointToLocalPointInRectangle(list.Scroll.content,e.position,e.pressEventCamera,out var point);target=Mathf.Clamp(Mathf.FloorToInt(-point.y/list.RowHeight),0,list.Count-1);list.PreviewInsertion(index,target);RectTransformUtility.ScreenPointToLocalPointInRectangle(list.Scroll.viewport,e.position,e.pressEventCamera,out var view);if(view.y> -25)list.SetOffset(list.Offset-Time.unscaledDeltaTime*260);else if(view.y< -list.Scroll.viewport.rect.height+25)list.SetOffset(list.Offset+Time.unscaledDeltaTime*260);row.anchoredPosition=new Vector2(origin.x,-target*list.RowHeight);}
 public void OnEndDrag(PointerEventData e){if(!dragging)return;dragging=false;row.localScale=Vector3.one;list.ResetInsertion();if(index!=target)commit?.Invoke(index,target);}
 void OnDisable(){if(!dragging)return;dragging=false;if(row)row.localScale=Vector3.one;if(list)list.ResetInsertion();}
}
}
