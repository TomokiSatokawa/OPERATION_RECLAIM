using CoreKit.UI;
using InGame.Common.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.Quest.UI
{
    /// <summary>
    /// Quest情報を画面に表示するクラス
    /// </summary>
    public class QuestUIView : MonoBehaviour
    {
        [SerializeField] private PanelControl _panel;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _mainText;
        [SerializeField] private GameObject _slider;
        [SerializeField] private Image _progressImage;
        [SerializeField] private TextMeshProUGUI _distanceText;
        [SerializeField] private TextMeshProUGUI _countText;
        [SerializeField] private MouseAreaDetector _mouseAreaDetector;
        [Header("演出設定")]
        [SerializeField] private QuestUIAnimationSettings _animationSettings = new();

        private bool _missingReferencesReported;
        private bool _isCountQuest;
        private bool _isPinEnabled;
        private bool _isShowing;
        private int _lastCount;
        private QuestUIAnimation _animation;

        private void OnEnable()
        {
            if (_mouseAreaDetector == null) return;

            _mouseAreaDetector.OnEnter += OnMouseAreaChanged;
            _mouseAreaDetector.OnExit += OnMouseAreaChanged;
            _animation?.SetHovered(_mouseAreaDetector.IsInside, false);
        }

        private void OnDisable()
        {
            if (_mouseAreaDetector != null)
            {
                _mouseAreaDetector.OnEnter -= OnMouseAreaChanged;
                _mouseAreaDetector.OnExit -= OnMouseAreaChanged;
            }

            _animation?.Stop();
            _animation?.SetHovered(false, false);
        }

        public void SetQuest(QuestData data)
        {
            if (!HasValidReferences()) return;

            if (data == null && !_isShowing)
            {
                _animation?.Stop();
                ApplyQuest(null);
                return;
            }

            if (!EnsureAnimation()) return;
            _animation.PlayTransition(_isShowing, data != null, () => ApplyQuest(data));
        }

        public void SetProgress(bool showProgress, float progress, float distance, int count, int requiredCount)
        {
            if (!HasValidReferences() || !_isShowing || _animation == null || _animation.IsChanging) return;

            _slider.SetActive(showProgress);
            if (showProgress) _animation.UpdateProgress(progress);
            if (_isCountQuest && count > _lastCount) _animation.PlayCountPulse();
            _lastCount = count;
            if (_countText != null)
            {
                if (_isCountQuest) _countText.text = $"{count}/{requiredCount}";
                if (_isPinEnabled) _distanceText.text = $"残り {Mathf.CeilToInt(distance)} m";
                return;
            }

            if (!_distanceText.gameObject.activeSelf) return;
            if (_isCountQuest && _isPinEnabled)
                _distanceText.text = $"{count}/{requiredCount}  残り {Mathf.CeilToInt(distance)} m";
            else if (_isCountQuest)
                _distanceText.text = $"{count}/{requiredCount}";
            else if (_isPinEnabled)
                _distanceText.text = $"残り {Mathf.CeilToInt(distance)} m";
        }

        private void ApplyQuest(QuestData data)
        {
            _isShowing = data != null;
            if (data == null)
            {
                _slider.SetActive(false);
                _distanceText.gameObject.SetActive(false);
                if (_countText != null) _countText.gameObject.SetActive(false);
                _panel.OnHidden();
                return;
            }

            _panel.OnActive();
            _titleText.text = data.Title;
            _mainText.text = data.MainText;
            _isCountQuest = data.IsCountQuest && data.RequiredCount > 1;
            _isPinEnabled = data.IsPinEnabled;
            _lastCount = 0;
            _slider.SetActive(false);
            _distanceText.gameObject.SetActive((_countText == null && _isCountQuest) || _isPinEnabled);
            if (_countText != null) _countText.gameObject.SetActive(_isCountQuest);
        }

        private bool EnsureAnimation()
        {
            if (_animation != null) return true;

            if (_canvasGroup == null)
                _canvasGroup = _panel.GetComponent<CanvasGroup>();
            RectTransform slider = _slider.transform as RectTransform;
            if (_canvasGroup == null || _panel.Rect == null || slider == null)
            {
                Debug.LogError("[Quest] パネルのCanvasGroupまたはRectTransformが設定されていません。", this);
                return false;
            }

            TextMeshProUGUI count = _countText != null ? _countText : _distanceText;
            _animation = new QuestUIAnimation(
                _panel, _canvasGroup, _titleText, _mainText, count, _progressImage, slider, _animationSettings);
            _animation.SetHovered(_mouseAreaDetector != null && _mouseAreaDetector.IsInside, false);
            return true;
        }

        private bool HasValidReferences()
        {
            if (_panel != null && _titleText != null && _mainText != null &&
                _slider != null && _progressImage != null && _distanceText != null) return true;

            if (!_missingReferencesReported)
            {
                Debug.LogError("[Quest] Quest UIの参照が設定されていません。", this);
                _missingReferencesReported = true;
            }

            return false;
        }

        private void OnMouseAreaChanged()
        {
            _animation?.SetHovered(_mouseAreaDetector.IsInside);
        }
    }
}
