using UnityEngine;
using UnityEngine.EventSystems;

namespace Gui
{
    public class CloseButton : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private bool state = false;

        public void OnPointerClick(PointerEventData eventData)
        {
            GuiManager.Instance.ToggleMenuCreator(false);
        }
    }
}