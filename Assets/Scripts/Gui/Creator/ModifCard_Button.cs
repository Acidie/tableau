using Michsky.DreamOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gui.Creator
{
    public class ModifCard_Button : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private ButtonManager text;

        private PersonalData personalData;
        private PersonData personData;  

        public void OnCreate(PersonalData data)
        {
            personalData = data;
            text.buttonText = data.name;

            button.onClick.AddListener(() =>
            {
                ModifierSelect.Instance.OnSelectModif(data);
            });
        }

        public void OnCreate(PersonData data)
        {
            personData = data;
            text.buttonText = data.name;

            button.onClick.AddListener(() =>
            {
                ModifierSelect.Instance.OnSelectModif(data);
            });
        }
    }
}
