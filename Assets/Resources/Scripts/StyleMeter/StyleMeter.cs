using System;
using UnityEngine;
using UnityEngine.UI;

namespace Resources.Scripts.StyleMeter
{
    public class StyleMeter : MonoBehaviour
    {
        [SerializeField] private Scoring Scoring;

        [SerializeField] private Image _styleImage;
        [SerializeField] private Image _wordImage;
        
        [SerializeField] private Sprite[] _styleSprites;
        [SerializeField] private Sprite[] _wordSprites;

        [SerializeField] private float[] CurrentScoreThresholds = {
            0, 50, 100, 150, 225, 350, 500, 700, 1000, 1500, 2500 };

        private int Index;

        public void ChangeStyle()
        {
            _styleImage.sprite = _styleSprites[Index];
            _wordImage.sprite = _wordSprites[Index];
        }

        void FixedUpdate()
        {
            GetSprite();
            ChangeStyle();
        }

        public void GetSprite()
        {
            int i = Array.BinarySearch(CurrentScoreThresholds, Scoring.PlayerScore);
            Index = Mathf.Clamp(i < 0 ? ~i : i, 0, _styleSprites.Length);
        }
    }
}
