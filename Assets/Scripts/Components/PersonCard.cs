using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PersonCard : DraggableItem
{
    private readonly string specialCharacter = "*";
    public PersonData data;


    private TextMeshProUGUI tmp;

    [SerializeField] private PersonalCard targetCard = null;
    

    public PersonCard Initialize(PersonData data)
    {
        this.data = data;

        if(!tmp)
            this.tmp = GetComponentInChildren<TextMeshProUGUI>();

        this.tmp.text = $"{data.name} <b>{(data.special ? specialCharacter : "")}</b>";

        name = $"{data.name}-person";

        return this;
    }

    public void UpdateData(PersonData data)
    {
        this.data = data;

        this.tmp.text = $"{data.name} <b>{(data.special ? specialCharacter : "")}</b>";

        name = $"{data.name}-person";
    }

    //public void OnDrop(PointerEventData eventData)
    //{
    //    GameObject dropped = eventData.pointerDrag;
    //    Debug.Log($"Drop on: {dropped.name}");
    //}

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);


    }

    public override void OnDrop(PointerEventData eventData)
    {
        PersonalCard targetCard = null;
        base.OnDrop(eventData);
        //collects.Clear();
        //personalCards.Clear();

        //Drag = eventData.pointerDrag;
        //Enter = eventData.pointerEnter;
        //Press = eventData.pointerPress;
        //Click = eventData.pointerClick;

        // Collecting data
        // Store the results
        List<RaycastResult> raycastResults = new List<RaycastResult>();

        // Perform raycast using current pointer event
        EventSystem.current.RaycastAll(eventData, raycastResults);

        //Debug.Log("Objects behind drop target:");

        // Iterate over results (this includes the drop target itself at index 0)
        foreach (var result in raycastResults)
        {
            // Skip the one we dropped on if you only want *behind* it
            if (result.gameObject == gameObject)
                continue;

            //Debug.Log(result.gameObject.name);

            //collects.Add(result.gameObject);

            if(result.gameObject.TryGetComponent<PersonalCard>(out var card))
            {
                //personalCards.Add(card);
                targetCard = card;
                break;
            }
        }

        if (targetCard)
        {
            if (this.targetCard)
            {
                this.targetCard.RemoveChildFromGroup(this);
            }

            targetCard.AddChildToGroup(this);
        }
        else
        {
            if (this.targetCard)
            {
                this.targetCard.RemoveChildFromGroup(this);
            }
        }

        //if (targetCard != null)
        //{
        //    targetCard.AddChildToGroup(this);

        //    if(this.targetCard != null)
        //    {
        //        this.targetCard?.RemoveChildFromGroup(this);
        //    }
        //}
        //else if(targetCard == null)
        //{
        //    this.targetCard.RemoveChildFromGroup(this);
        //    //this.targetCard = null;
        //}

        this.targetCard = targetCard;
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        base.OnBeginDrag(eventData);
        if (this.targetCard)
            this.targetCard.RemoveChildFromGroup(this);
        this.gameObject.transform.SetParent(TableManager.Instance.SelectedCanvas.transform);
    }
}