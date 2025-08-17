using Michsky.DreamOS;
using UnityEngine;

namespace Gui.Creator
{
    public class PersonalModifier : MonoBehaviour
    {
        [SerializeField] private CustomInputField Inputfield;
        [SerializeField] private ColorPickerOs colorPickerOs;

        private string personalName => Inputfield.inputText.text;
        private Color color => colorPickerOs.color;

        private PersonalData personalData;

        public void OnLoad(PersonalData data)
        {
            this.personalData = data;
            Inputfield.inputText.text = data.name;
            colorPickerOs.ForceColor(data.color);
        }

        public void OnUpdate()
        {
            personalData.name = personalName;
            personalData.color = color;
            DataManager.Instance.UpdatePersonal(personalData);

            ModifierSelect.Instance.ReturnToSelectionMenu();
            ModifierSelect.Instance.ShowNotif(personalData, DataActionType.Update);
        }

        public void OnDelete()
        {
            DataManager.Instance.RemovePersonal(personalData);

            ModifierSelect.Instance.ShowNotif(personalData, DataActionType.Delete);
            ModifierSelect.Instance.ReturnToSelectionMenu();
        }
    }
}