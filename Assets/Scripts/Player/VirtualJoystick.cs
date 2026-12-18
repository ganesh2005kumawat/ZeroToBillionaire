using UnityEngine;
using UnityEngine.EventSystems;
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background, handle; public MobileThirdPersonController player; public float handleRange = 55;
    public void OnPointerDown(PointerEventData e) { OnDrag(e); }
    public void OnDrag(PointerEventData e) { if (!background || !handle) return; RectTransformUtility.ScreenPointToLocalPointInRectangle(background, e.position, e.pressEventCamera, out Vector2 p); Vector2 n = Vector2.ClampMagnitude(new Vector2(p.x/(background.rect.width*.5f), p.y/(background.rect.height*.5f)),1); handle.anchoredPosition=n*handleRange; if(player) player.SetMoveInput(n); }
    public void OnPointerUp(PointerEventData e) { if(handle) handle.anchoredPosition=Vector2.zero; if(player) player.SetMoveInput(Vector2.zero); }
}
