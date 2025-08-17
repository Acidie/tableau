using Michsky.DreamOS;
using UnityEngine;

namespace Gui.Creator
{
    public class PersonModifier : MonoBehaviour
    {
        [SerializeField] private CustomInputField inputfield;
        [SerializeField] private SwitchButton switchbutton;

        private bool specialState => switchbutton.getState;
        private string personName => inputfield.inputText.text;

        private PersonData personData;

        public void OnLoad(PersonData data)
        {
            this.personData = data;
            inputfield.inputText.text = data.name;
            switchbutton.ForceState(data.special);
        }

        public void OnUpdate()
        {
            personData.name = personName;
            personData.special = specialState;
            DataManager.Instance.UpdatePerson(personData);

            ModifierSelect.Instance.ShowNotif(personData, DataActionType.Update);
            ModifierSelect.Instance.ReturnToSelectionMenu();
        }

        public void OnDelete()
        {
            DataManager.Instance.RemovePerson(personData);

            ModifierSelect.Instance.ShowNotif(personData, DataActionType.Update);
            ModifierSelect.Instance.ReturnToSelectionMenu();
        }
    }
}