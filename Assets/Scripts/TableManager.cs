using DG.Tweening;
using Gui;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-998)]
public class TableManager : MonoBehaviour
{
    private static TableManager _instance;
    public static TableManager Instance;

    [SerializeField] private Image background;
    [SerializeField] private Canvas root;
    public Canvas Root => root;
    [SerializeField] private Canvas selectedCanvas;
    public Canvas SelectedCanvas => selectedCanvas;

    [SerializeField] private List<PersonalCard> personalCards = new();
    [SerializeField] private List<PersonCard> childCards = new();



    public void Awake()
    {
        Instance = this;
    }

    public void Start()
    {
        //personalCards.Add(Instantiate(GameSettings.Instance.Prefab_PersonalCard,root.transform).GetComponent<PersonalCard>().Initialize(DataTemp.PersonalNames.First()));

        //childCards.Add(Instantiate(GameSettings.Instance.Prefab_PersonCard, root.transform).GetComponent<PersonCard>().Initialize(DataTemp.ChildNames[0]));
        //CreateTemplateCardPerson();

        Load();
    }

    private void Load()
    {
        DataManager.Instance.GetPersonalDatas().ForEach((item) =>
        {
            var a = Instantiate(GameSettings.Instance.Prefab_PersonalCard, root.transform).GetComponent<PersonalCard>();
            a.Initialize(item);
            personalCards.Add(a);
        });

        foreach(var item in DataManager.Instance.GetPersonDatas())
        {
            var a = Instantiate(GameSettings.Instance.Prefab_PersonCard, root.transform).GetComponent<PersonCard>();
            a.Initialize(item);
            childCards.Add(a);
        }
    }

    public void AddPersonal(PersonalData data,DataActionType actionType)
    {
        if(actionType == DataActionType.Delete)
        {
            var a = personalCards.Find((e) => e.data.id == data.id);
            Destroy(a.gameObject);
            personalCards.RemoveAll((e) => e == null);
        }
        else if(actionType == DataActionType.Update)
        {
            var a = personalCards.FindIndex((e) => e.data.id == data.id);
            personalCards[a].UpdateData(data);
        }
        else if(actionType == DataActionType.Create)
        {
            var a = Instantiate(GameSettings.Instance.Prefab_PersonalCard,root.transform).GetComponent<PersonalCard>();
            a.Initialize(data);
            personalCards.Add(a);
        }
    }

    public void AddPerson(PersonData data, DataActionType actionType)
    {
        if (actionType == DataActionType.Delete)
        {
            var a = childCards.Find((e) => e.data.id == data.id);
            Destroy(a.gameObject);
            childCards.RemoveAll((e) => e == null);
        }
        else if (actionType == DataActionType.Update)
        {
            var a = childCards.FindIndex((e) => e.data.id == data.id);
            childCards[a].UpdateData(data);
        }
        else if (actionType == DataActionType.Create)
        {
            var a = Instantiate(GameSettings.Instance.Prefab_PersonCard, root.transform).GetComponent<PersonCard>();
            a.Initialize(data);
            childCards.Add(a);
        }
    }
}