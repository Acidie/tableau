using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PersonalCard : DraggableItem
{
    public PersonalData data;

    private TextMeshProUGUI tmp;

    public List<PersonCard> personCards = new();

    [SerializeField] private Image selfContainer;
    [SerializeField] private Image extendsZone;
    [SerializeField] private Image content;
    private readonly float offsetYOuter = 175f;
    

    public PersonalCard Initialize(PersonalData data)
    {
        this.data = data;
        //this.id = id;

        if (!tmp)
            this.tmp = GetComponentInChildren<TextMeshProUGUI>();

        this.tmp.text = data.name;

        name = $"{this.data.name}-group";

        extendsZone.color = data.color;
        content.color = data.color;

        return this;
    }

    public void UpdateData(PersonalData data)
    {
        this.data = data;

        this.tmp.text = data.name;

        name = $"{this.data.name}-group";

        extendsZone.color = data.color;
        content.color = data.color;
    }

    public void AddChildToGroup(PersonCard card)
    {
        personCards.Add(card);

        card.transform.SetParent(content.transform);

        ContentGridUpdate();
    }

    public void RemoveChildFromGroup(PersonCard card)
    {
        personCards.Remove(card);
        card.transform.SetParent(TableManager.Instance.Root.transform);

        ContentGridUpdate();
    }

    public override void OnDrop(PointerEventData eventData)
    {
        base.OnDrop(eventData);

        //Debug.Log($"<color=red>Collecting drop from:{eventData.pointerDrag}</color>");
    }

    private void ContentGridUpdate()
    {
        // modify the Hight of recttransfrom of container zone extends
        //float baseHeight = 350f;
        //float calculatedHeight = personCards.Count * 50 + (personCards.Count- 2) * 10f;

        //extendsZone.rectTransform.rect.height = calculatedHeight;

        //float h = content.rectTransform.rect.height;
        ////extendsZone. = h;
        //extendsZone.rectTransform.localScale = new Vector3(extendsZone.rectTransform.localScale.x, h, extendsZone.rectTransform.localScale.z);

        Vector2 size = extendsZone.rectTransform.sizeDelta;
        size.y = content.rectTransform.rect.height + offsetYOuter;
        extendsZone.rectTransform.sizeDelta = size;

        //selfContainer.rectTransform.sizeDelta = size;

        //extendsZone.Rebuild(CanvasUpdate.Layout);
        //ContentSizeFitter fitter = extendsZone.GetComponent<ContentSizeFitter>();
        
        //Debug.Log($"{}");
    }
}