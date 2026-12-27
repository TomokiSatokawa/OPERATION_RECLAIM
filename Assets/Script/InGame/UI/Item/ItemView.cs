using System;
using CoreKit.UI.Selector;
using DG.Tweening;
using InGame.Item;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.Item
{
    /// <summary>
    /// アイテムの画像と選択枠を一緒に表示・アニメーションする。
    /// </summary>
    public class ItemView : MonoBehaviour, ISelectable<ItemView>
    {
        [SerializeField] private Image _image;
        [SerializeField] private Image _outLine;

        private Tween _highlightTween;
        private float _highlightScale = 1f;
        private float _revealScale = 1f;

        public ItemData Data { get; private set; }
        internal float DisplayX => transform.localPosition.x + _image.rectTransform.anchoredPosition.x;

        public event Action<ItemView> OnClick;

        private void OnDisable()
        {
            _highlightTween?.Kill();
        }

        public void Initialize(ItemData data)
        {
            Data = data;
            _image.sprite = data.Image;
            OnDeselect();
        }

        public void OnDeselect()
        {
            _outLine.gameObject.SetActive(false);
        }

        public void OnSelect()
        {
            _outLine.gameObject.SetActive(true);
        }

        internal void AnimateScale(float scale, float duration)
        {
            _highlightTween?.Kill();
            if (duration <= 0f)
            {
                SetHighlightScale(scale);
                return;
            }

            _highlightTween = DOVirtual.Float(_highlightScale, scale, duration, SetHighlightScale)
                .SetEase(Ease.OutQuad)
                .OnKill(() => _highlightTween = null);
        }

        internal Tween CreateExpansion(float offsetX, float duration)
        {
            // 順番待ちの間は選択中のアイテムに重ならないように隠す。
            SetOffsetX(offsetX);
            SetRevealScale(0f);
            return DOVirtual.Float(0f, 1f, duration, progress =>
            {
                SetOffsetX(offsetX * (1f - progress));
                SetRevealScale(progress);
            }).SetEase(Ease.OutCubic);
        }

        internal Tween CreateCollapse(float offsetX, bool selected, float duration)
        {
            _highlightTween?.Kill();
            float startX = _image.rectTransform.anchoredPosition.x;
            float startScale = _revealScale * _highlightScale;
            _highlightScale = 1f;
            return DOVirtual.Float(0f, 1f, duration, progress =>
            {
                SetOffsetX(Mathf.Lerp(startX, offsetX, progress));
                SetRevealScale(Mathf.Lerp(startScale, selected ? 1f : 0f, progress));
            }).SetEase(Ease.InOutQuad);
        }

        internal Tween CreateReturn(float offsetX, float duration)
        {
            return DOTween.To(() => _image.rectTransform.anchoredPosition.x, SetOffsetX, offsetX, duration)
                .SetEase(Ease.OutCubic);
        }

        internal void ResetVisuals()
        {
            _highlightTween?.Kill();
            _highlightScale = 1f;
            SetRevealScale(1f);
            SetOffsetX(0f);
        }

        private void SetOffsetX(float offsetX)
        {
            // 親の位置は HorizontalLayoutGroup が管理するため、子の表示だけを動かす。
            Vector2 position = _image.rectTransform.anchoredPosition;
            position.x = offsetX;
            _image.rectTransform.anchoredPosition = position;
            _outLine.rectTransform.anchoredPosition = position;
        }

        private void SetHighlightScale(float scale)
        {
            _highlightScale = scale;
            UpdateScale();
        }

        private void SetRevealScale(float scale)
        {
            _revealScale = scale;
            UpdateScale();
        }

        private void UpdateScale()
        {
            Vector3 scale = Vector3.one * (_highlightScale * _revealScale);
            _image.rectTransform.localScale = scale;
            _outLine.rectTransform.localScale = scale;
        }
    }
}
