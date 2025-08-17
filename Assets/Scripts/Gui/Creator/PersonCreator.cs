using Michsky.DreamOS;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gui.Creator
{
    public class PersonCreator : MonoBehaviour
    {
        [SerializeField] private CustomInputField inputfield;
        [SerializeField] private SwitchButton switchButton;

        private bool specialState => switchButton.getState;
        private string personName => inputfield.inputText.text;

        public void OnCreate()
        {
            PersonData data = new PersonData(personName, specialState);
            DataManager.Instance.AddPerson(data);

            ModifierSelect.Instance.ReturnToSelectionMenu();
            ModifierSelect.Instance.ShowNotif(data, DataActionType.Create);

            inputfield.inputText.text = string.Empty;
        }

        public void OnCancel()
        {
            inputfield.inputText.text = string.Empty;
            switchButton.ForceState(false);

            ModifierSelect.Instance.ReturnToSelectionMenu();
        }
    }
}