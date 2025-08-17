using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gui
{
    public class NotificationCell : MonoBehaviour
    {
        private const float showTime = 2f;
        private const float transitionTime = 1.25f;
        private RectTransform rt;

        [Header("Position")]
        [SerializeField] private float hiddenPosition;
        [SerializeField] private float showingPosition;
        [Space(10)]

        [Header("Components")]
        [SerializeField] private TextMeshProUGUI titleTxt;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI contentTxt;
        [Space(10)]

        [Header("Fields")]
        public string title;
        public string message;
        public Sprite icon;
        [Space(10)]

        [Header("Icon Type")]
        public Sprite addIcon;
        public Sprite updateIcon;
        public Sprite deleteIcon;

        public void Awake()
        {
            rt = GetComponent<RectTransform>();
        }

        public void Setup(string title, string content, DataActionType dataAction)
        {
            switch (dataAction)
            {
                case DataActionType.Create:
                    iconImage.sprite = addIcon;
                    break;
                case DataActionType.Update:
                    iconImage.sprite = updateIcon;
                    break;
                case DataActionType.Delete:
                    iconImage.sprite = deleteIcon;
                    break;
                case DataActionType.Cancel:
                    break;
            }

            titleTxt.text = title;
            contentTxt.text = content;

            TransitionNotif(true);
        }

        public async UniTask ShowNotif()
        {

        }

        public async UniTask TransitionNotif(bool show)
        {
            if (show)
            {
                await rt.DOAnchorPosY(hiddenPosition, 0f).AsyncWaitForCompletion();
                await rt.DOAnchorPosY(showingPosition, transitionTime).AsyncWaitForCompletion();
                await UniTask.WaitForSeconds(showTime);
                await TransitionNotif(false);
            }
            else
            {
                await rt.DOAnchorPosY(showingPosition, 0f).AsyncWaitForCompletion();
                await rt.DOAnchorPosY(hiddenPosition, transitionTime).AsyncWaitForCompletion();
            }
        }

        public void HideNotif()
        {
            rt.DOAnchorPosY(hiddenPosition, 0f);
        }

        [ContextMenu("Hide")]
        private void ContextHide()
        {
            //transform.DOLocalMoveY(hiddenPosition,transitionTime);
            rt.DOAnchorPosY(hiddenPosition, transitionTime);
        }

        [ContextMenu("Show")]
        private void ContextShow()
        {
            //transform.DOLocalMoveY(showingPosition,transitionTime);
            rt.DOAnchorPosY(showingPosition, transitionTime);
        }
    }
}
