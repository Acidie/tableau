using UnityEngine;
using UnityEngine.EventSystems;

public class GroupComponent : DraggableItem, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
    }
}