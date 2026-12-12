using UnityEngine;using UnityEngine.EventSystems;using UnityEngine.UI;
namespace Beatsprint.Game {
public sealed class AeroButtonMotion:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISelectHandler,IDeselectHandler,IPointerDownHandler,IPointerUpHandler {
 bool hover,focus,pressed;Button button;
 void Awake(){button=GetComponent<Button>();}
 void Update(){bool reduced=GameFlowController.Instance&&GameFlowController.Instance.Saves.Data.options.reducedMotion;float scale=!button||!button.interactable||reduced?1:pressed?.975f:hover||focus?1.018f:1;transform.localScale=Vector3.Lerp(transform.localScale,Vector3.one*scale,1-Mathf.Exp(-Time.unscaledDeltaTime*18));}
 public void OnPointerEnter(PointerEventData e){hover=true;if(button&&button.interactable)MenuClickFeedback.Play(false);}public void OnPointerExit(PointerEventData e){hover=pressed=false;}public void OnSelect(BaseEventData e){focus=true;}public void OnDeselect(BaseEventData e){focus=pressed=false;}public void OnPointerDown(PointerEventData e){pressed=true;if(button&&button.interactable)MenuClickFeedback.Play(true);}public void OnPointerUp(PointerEventData e){pressed=false;}
}
}
