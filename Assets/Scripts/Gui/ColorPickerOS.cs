using UnityEngine;
using UnityEngine.UI;

namespace Gui
{
    public class ColorPickerOs : MonoBehaviour
    {
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private ColorPicker colorPicker;
        [SerializeField] private Image previewColor;


        public Color color => _color;

        private void Awake()
        {
            colorPicker.onColorChanged += ColorPicker_onColorChanged;
        }

        private void ColorPicker_onColorChanged(Color obj)
        {
            if(_color != obj)
            {
                _color = obj;
                previewColor.color = _color;
            }
        }

        public void Refresh()
        {
            
        }

        public void ForceColor(Color color)
        {
            colorPicker.GetModifiedMaterial();
            colorPicker.color = color;
        }
    }
}