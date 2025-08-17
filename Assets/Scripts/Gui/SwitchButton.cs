using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gui
{
    public class SwitchButton : MonoBehaviour, IPointerClickHandler
    {
        private Animator switchAnimator;
        private Button button;

        private bool state = false;

        public bool getState => state;

        public void Awake()
        {
            switchAnimator = GetComponent<Animator>();
            button = GetComponent<Button>();
        }

        private void SwitchState()
        {
            if (switchAnimator == null)
                Awake();

            if (state)
            {
                switchAnimator.Play("Switch On");
            }
            else
            {
                switchAnimator.Play("Switch Off");
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            state = !state;
            SwitchState();
        }

        public void ForceState(bool state)
        {
            this.state = state;
            SwitchState();
        }
    }
}