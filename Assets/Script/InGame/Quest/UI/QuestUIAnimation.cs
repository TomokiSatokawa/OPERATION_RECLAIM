using System;
using CoreKit.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.Quest.UI
{
    /// <summary>
    /// クエストUIの切り替えと進捗更新の演出を担当するクラス
    /// </summary>
    public sealed class QuestUIAnimation
    {
        private readonly QuestUIAnimationSettings _settings;
        private readonly PanelControl _panel;
        private readonly QuestPanelVisibility _visibility;
        private readonly RectTransform _rect;
        private readonly TextMeshProUGUI _title;
        private readonly TextMeshProUGUI _body;
        private readonly RectTransform _countRect;
        private readonly RectTransform _sliderRect;
        private readonly Image _fill;
        private readonly Vector2 _position;
        private readonly Vector3 _countScale;
        private readonly Vector3 _sliderScale;
        private readonly Vector2 _sliderPosition;
        private readonly Color _fillColor;
        private readonly float _titleAlpha;
        private readonly float _bodyAlpha;
        private Sequence _transition;
        private Sequence _countPulse;
        private Vector2 _countPosition;
        private Vector3 _countCenter;
        private Vector3 _sliderCenter;
        private bool _isPulsing;

        public bool IsChanging { get; private set; }

        public QuestUIAnimation(PanelControl panel, CanvasGroup group, TextMeshProUGUI title,
            TextMeshProUGUI body, TextMeshProUGUI count, Image fill, RectTransform slider,
            QuestUIAnimationSettings settings)
        {
            _settings = settings ?? new QuestUIAnimationSettings();
            _panel = panel;
            _visibility = new QuestPanelVisibility(panel, group, _settings);
            _rect = panel.Rect;
            _title = title;
            _body = body;
            _countRect = count.rectTransform;
            _sliderRect = slider;
            _fill = fill;
            _position = _rect.anchoredPosition;
            _countScale = _countRect.localScale;
            _sliderScale = slider.localScale;
            _sliderPosition = slider.anchoredPosition;
            _fillColor = fill.color;
            _titleAlpha = title.alpha;
            _bodyAlpha = body.alpha;
        }

        public void PlayTransition(bool wasVisible, bool showNext, Action applyQuest)
        {
            Stop();
            IsChanging = true;
            _transition = DOTween.Sequence().SetUpdate(true).SetLink(_panel.gameObject);

            if (wasVisible)
            {
                if (_fill.gameObject.activeInHierarchy)
                {
                    _sliderCenter = _sliderRect.TransformPoint(_sliderRect.rect.center);
                    _transition.Append(_fill.DOFillAmount(1f, _settings.CompleteFillDuration).SetEase(Ease.OutQuad));
                    _transition.Append(_fill.DOColor(Color.white, _settings.HighlightDuration));
                    _transition.Join(_sliderRect.DOScale(_sliderScale * _settings.CompletionScale, _settings.HighlightDuration)
                        .SetEase(Ease.OutQuad).OnUpdate(CenterSlider));
                }
                _transition.Append(_visibility.FadeQuest(0f, _settings.ExitDuration));
                if (_fill.gameObject.activeInHierarchy)
                {
                    _transition.Join(_sliderRect.DOScale(_sliderScale, _settings.ExitDuration)
                        .SetEase(Ease.InOutQuad).OnUpdate(CenterSlider));
                }
                if (showNext) _transition.AppendInterval(_settings.TransitionDelay);
            }

            _transition.AppendCallback(() =>
            {
                applyQuest();
                if (!showNext) return;

                ResetSliderScale();
                _visibility.SetQuestAlpha(0f);
                _rect.anchoredPosition = _position - Vector2.right * _settings.SlideDistance;
                _title.alpha = 0f;
                _body.alpha = 0f;
                _fill.fillAmount = 0f;
                IsChanging = false;
            });

            if (showNext)
            {
                float enterStart = _transition.Duration();
                _transition.Append(_visibility.FadeQuest(1f, _settings.EnterDuration));
                _transition.Join(_rect.DOAnchorPos(_position, _settings.EnterDuration).SetEase(Ease.OutCubic));
                _transition.Join(_title.DOFade(_titleAlpha, _settings.TextFadeDuration));
                _transition.Insert(enterStart + _settings.TitleDelay,
                    _body.DOFade(_bodyAlpha, _settings.TextFadeDuration));
            }

            _transition.OnComplete(() =>
            {
                _fill.color = _fillColor;
                IsChanging = false;
            });
        }

        public void SetHovered(bool hovered, bool animate = true)
        {
            _visibility.SetHovered(hovered, animate);
        }

        public void UpdateProgress(float progress)
        {
            float current = _fill.fillAmount;
            float blend = 1f - Mathf.Exp(-_settings.ProgressSpeed * Time.unscaledDeltaTime);
            float next = Mathf.Lerp(current, progress, blend);
            _fill.fillAmount = Mathf.Abs(next - progress) <= _settings.ProgressTolerance ? progress : next;
        }

        public void PlayCountPulse()
        {
            ResetCountPulse();
            _isPulsing = true;
            _countPosition = _countRect.anchoredPosition;
            _countCenter = _countRect.TransformPoint(_countRect.rect.center);
            _countPulse = DOTween.Sequence().SetUpdate(true).SetLink(_panel.gameObject)
                .Append(_countRect.DOScale(_countScale * _settings.CountScale, _settings.CountPulseDuration)
                    .SetEase(Ease.OutQuad).OnUpdate(CenterCount))
                .Append(_countRect.DOScale(_countScale, _settings.CountPulseDuration)
                    .SetEase(Ease.InOutQuad).OnUpdate(CenterCount))
                .OnComplete(ResetCountPosition);
        }

        public void Stop()
        {
            _transition?.Kill();
            ResetCountPulse();
            _transition = null;
            _countPulse = null;
            _rect.anchoredPosition = _position;
            ResetSliderScale();
            _title.alpha = _titleAlpha;
            _body.alpha = _bodyAlpha;
            _fill.color = _fillColor;
            _visibility.SetQuestAlpha(_panel.IsActive ? 1f : 0f);
            IsChanging = false;
        }

        private void CenterCount()
        {
            _countRect.position += _countCenter - _countRect.TransformPoint(_countRect.rect.center);
        }

        private void CenterSlider()
        {
            _sliderRect.position += _sliderCenter - _sliderRect.TransformPoint(_sliderRect.rect.center);
        }

        private void ResetSliderScale()
        {
            _sliderRect.localScale = _sliderScale;
            _sliderRect.anchoredPosition = _sliderPosition;
        }

        private void ResetCountPulse()
        {
            _countPulse?.Kill();
            _countPulse = null;
            if (_isPulsing) ResetCountPosition();
        }

        private void ResetCountPosition()
        {
            _countRect.localScale = _countScale;
            _countRect.anchoredPosition = _countPosition;
            _isPulsing = false;
        }
    }

    /// <summary>
    /// クエスト切り替えとマウスの重なりからパネルの透明度と入力の通過を制御する。
    /// </summary>
    internal sealed class QuestPanelVisibility
    {
        private readonly PanelControl _panel;
        private readonly CanvasGroup _group;
        private readonly QuestUIAnimationSettings _settings;
        private Tween _hoverFade;
        private float _questAlpha;
        private float _hoverAlpha = 1f;
        private bool _hovered;

        public QuestPanelVisibility(PanelControl panel, CanvasGroup group, QuestUIAnimationSettings settings)
        {
            _panel = panel;
            _group = group;
            _settings = settings;
            _questAlpha = group.alpha;
        }

        public void SetHovered(bool hovered, bool animate)
        {
            _hoverFade?.Kill();
            _hovered = hovered;
            float target = hovered ? 0f : 1f;
            if (!animate || !_panel.IsActive || Mathf.Approximately(_hoverAlpha, target))
            {
                SetHoverAlpha(target);
                return;
            }

            RefreshVisibility();
            float duration = hovered ? _settings.HoverFadeOutDuration : _settings.HoverFadeInDuration;
            _hoverFade = DOTween.To(() => _hoverAlpha, SetHoverAlpha, target, duration)
                .SetDelay(hovered ? 0f : _settings.HoverReturnDelay)
                .SetEase(hovered ? Ease.OutQuad : Ease.OutCubic)
                .SetUpdate(true).SetLink(_panel.gameObject)
                .OnKill(() => _hoverFade = null);
        }

        public Tween FadeQuest(float target, float duration)
        {
            return DOTween.To(() => _questAlpha, SetQuestAlpha, target, duration);
        }

        public void SetQuestAlpha(float alpha)
        {
            _questAlpha = alpha;
            RefreshVisibility();
        }

        private void SetHoverAlpha(float alpha)
        {
            _hoverAlpha = alpha;
            RefreshVisibility();
        }

        private void RefreshVisibility()
        {
            // クエスト切り替え中もマウスによる非表示を維持する。
            _group.alpha = _questAlpha * _hoverAlpha;
            _group.blocksRaycasts = _panel.IsActive && !_hovered && _hoverAlpha >= 1f && _questAlpha > 0f;
        }
    }
}
