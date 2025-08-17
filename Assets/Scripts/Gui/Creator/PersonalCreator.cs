using Cysharp.Threading.Tasks.Triggers;
using Michsky.DreamOS;
using UnityEngine;

namespace Gui.Creator
{
    public class PersonalCreator : MonoBehaviour
    {
        [SerializeField] private CustomInputField Inputfield;
        [field:SerializeField] private string personalName => Inputfield.inputText.text;
        [SerializeField] private ColorPickerOs colorPickerOs;

        public void OnCreate()
        {
            //Debug.Log($"Create: {personalName}");

            PersonalData data = new(personalName, colorPickerOs.color);
            DataManager.Instance.AddPersonal(data);

            ModifierSelect.Instance.ShowNotif(data,DataActionType.Create);
            ModifierSelect.Instance.ReturnToSelectionMenu();

            Inputfield.inputText.text = string.Empty;
        }

        public void OnCancel()
        {
            Inputfield.inputText.text = string.Empty;
            colorPickerOs.Refresh();

            ModifierSelect.Instance.ReturnToSelectionMenu();
        }
    }
}