using UnityEngine;
using UnityEngine.EventSystems;

public class StopNetworkUIMovement : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        NetowrkUIMover.SetIsElementsMove(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        NetowrkUIMover.SetIsElementsMove(true);
    }
}
