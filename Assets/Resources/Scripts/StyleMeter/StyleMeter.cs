using UnityEngine;
using UnityEngine.UI;

namespace Resources.Scripts.StyleMeter
{
    public class StyleMeter : MonoBehaviour
    {
        [SerializeField] private Image _styleImage;
        [SerializeField] private Image _wordImage;
        
        [SerializeField] private Sprite[] _styleSprites;
        [SerializeField] private Sprite[] _wordSprites;

        private int index;
        
        public void ChangeStyle()
        {
            _styleImage.sprite = _styleSprites[index];
            _wordImage.sprite = _wordSprites[index];
        }


    }
}
