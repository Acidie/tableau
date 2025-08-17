using UnityEngine;

namespace Gui
{
    public class GuiManager : MonoBehaviour
    {
        private static GuiManager _instance;
        public static GuiManager Instance => _instance;

        [SerializeField] private Canvas root;

        private void Awake()
        {
            _instance = this;
        }

        public void ToggleMenuCreator(bool state)
        {
            root.gameObject.SetActive(state);
        }
    }
}