using Gui.Creator;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Gui
{
    [DefaultExecutionOrder(-997)]
    public class ModifierSelect : MonoBehaviour
    {
        public static ModifierSelect Instance { get; private set; }
        [SerializeField] private NotificationCell notif;

        [SerializeField] private PersonalCreator personalCreator;
        [SerializeField] private PersonalModifier personalModifier;
        [Space(10)]
        [SerializeField] private PersonCreator personCreator;
        [SerializeField] private PersonModifier personModifier;
        [Space(10)]
        [SerializeField] private GameObject containerSelection;
        [Space(10)]
        [SerializeField] private GameObject modifTable;
        [SerializeField] private Transform contentTransform;
        [Space(20)]
        //public List<PersonalData> personalDatas = new();
        //public List<PersonData> personDatas = new();

        //public PersonalData personalTest;
        //public PersonData personTest;

        [SerializeField] private ModifCard_Button card_Button;

        public void Awake()
        {
            Instance = this;

            //DataManager.Instance.AddPerson(personTest);
            //DataManager.Instance.AddPersonal(personalTest);

            //DataManager.Instance.AddPersonal(new PersonalData("Nanite", Color.purple));
            //DataManager.Instance.AddPerson(new PersonData("Goo", true));
            //DataManager.Instance.AddPerson(new PersonData("WAAA", false));

            notif.HideNotif();
        }

        public void Open()
        {
            gameObject.SetActive(true);
        }
        public void Close()
        {
            gameObject.SetActive(false);
        }

        public void CreatePeronal()
        {
            containerSelection.SetActive(false);

            personalCreator.gameObject.SetActive(true);
        }
        public void ModifyPersonal()
        {
            containerSelection.SetActive(false);

            foreach (var item in DataManager.Instance.GetPersonalDatas())
            {
                Instantiate(card_Button, contentTransform).OnCreate(item);
            }

            modifTable.SetActive(true);
        }

        public void CreatePerson()
        {
            containerSelection.SetActive(false);

            personCreator.gameObject.SetActive(true);
        }
        public void ModifyPerson()
        {
            containerSelection.SetActive(false);

            foreach(var item in DataManager.Instance.GetPersonDatas())
            {
                Instantiate(card_Button, contentTransform).OnCreate(item);
            }

            modifTable.SetActive(true);
        }

        public void ShowNotif(PersonalData data, DataActionType actionType)
        {
            string title = "", content = "";
            if (actionType == DataActionType.Delete)
            {
                title = "Suppresion de personnel";
                content = $"Supression du personnel {data.name}";
            }
            else if (actionType == DataActionType.Create)
            {
                title = "Création de personnel";
                content = $"Création du personnel {data.name}";
            }
            else if (actionType == DataActionType.Update)
            {
                title = "Modification de personnel";
                content = $"Modification du personnel {data.name}";
            }

            notif.Setup(title, content, actionType);
        }

        public void ShowNotif(PersonData data, DataActionType actionType)
        {
            string title = "", content = "";
            if (actionType == DataActionType.Delete)
            {
                title = "Suppresion de l'enfant";
                content = $"Supression de l'enfant {data.name}";
            }
            else if (actionType == DataActionType.Create)
            {
                title = "Création de l'enfant";
                content = $"Création de l'enfant {data.name}";
            }
            else if (actionType == DataActionType.Update)
            {
                title = "Modification de l'enfant";
                content = $"Modification de l'enfant {data.name}";
            }

            notif.Setup(title, content, actionType);
        }

        public void ReturnToSelectionMenu()
        {
            personalCreator.gameObject.SetActive(false);
            personalModifier.gameObject.SetActive(false);
            personCreator.gameObject.SetActive(false);
            personModifier.gameObject.SetActive(false);
            containerSelection.SetActive(true);
        }

        public void OnSelectModif(PersonalData data)
        {
            containerSelection.SetActive(false);
            modifTable.SetActive(false);

            for(int i =0; i<contentTransform.childCount; i++)
            {
                Destroy(contentTransform.GetChild(i).gameObject);
            }

            personalModifier.OnLoad(data);
            personalModifier.gameObject.SetActive(true);
        }

        public void OnSelectModif(PersonData data)
        {
            containerSelection.SetActive(false);
            modifTable.SetActive(false);
            for (int i = 0; i < contentTransform.childCount; i++)
            {
                Destroy(contentTransform.GetChild(i).gameObject);
            }
            personModifier.OnLoad(data);
            personModifier.gameObject.SetActive(true);
        }

       
    }

    public enum DataActionType
    {
        Create, Update, Delete, Cancel
    }
}