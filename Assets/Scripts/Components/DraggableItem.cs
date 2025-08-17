using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    private Vector3 clickOffset;
    [SerializeField] protected Vector3 offset;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("Begin Drag");

        // Get offset between mouse position and the element's pivot
        //RectTransformUtility.ScreenPointToLocalPointInRectangle(
        //    rectTransform,
        //    eventData.position,
        //    eventData.pressEventCamera,
        //    out var localPointerPos
        //);

        //clickOffset = rectTransform.localPosition - (Vector3)localPointerPos;
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("Dragging!");
        transform.position = eventData.position;
        Vector3 offsetCalc = transform.position;
        offsetCalc.z = offset.z;
        transform.position = offsetCalc;

        //if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
        //    TableManager.Instance.Root.transform as RectTransform,
        //    eventData.position,
        //    eventData.pressEventCamera,
        //    out var localPoint))
        //{
        //    rectTransform.localPosition = localPoint + (Vector2)clickOffset;
        //}
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        //Debug.Log("End drag");
    }

    public virtual void OnDrop(PointerEventData eventData)
    {
        //Debug.Log($"Called from:{name} on:{eventData.pointerDrag}");
    }
}