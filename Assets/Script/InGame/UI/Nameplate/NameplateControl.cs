using DG.Tweening;
using TMPro;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// 味方の名前と指示を表示し、照準に合わせてネームプレートを開閉する。
    /// </summary>
    public class NameplateControl : MonoBehaviour
    {
        private const float FocusScale = 1.1f;
        private const float TransitionTime = 0.16f;
        private const float CommandFadeTime = 0.1f;
        private const string NoCommand = "指示なし";

        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private RectTransform _rect;
        [SerializeField] private RectTransform _nameBackground;
        [SerializeField] private TextMeshProUGUI _commandText;

        private Sequence _transition;

        public RectTransform Rect => _rect;
        public RectTransform NameBackground => _nameBackground;

        private void OnDisable()
        {
            _transition?.Rewind();
        }

        public void Initialize(string allyName)
        {
            _nameText.text = allyName;
            _commandText.alpha = 0f;
            Vector2 expandedSize = _nameBackground.sizeDelta;
            expandedSize.y += _commandText.rectTransform.rect.height;

            _transition = DOTween.Sequence()
                .Append(_rect.DOScale(FocusScale, TransitionTime).SetEase(Ease.OutCubic))
                .Join(_nameBackground.DOSizeDelta(expandedSize, TransitionTime).SetEase(Ease.OutCubic))
                .Insert(TransitionTime - CommandFadeTime, _commandText.DOFade(1f, CommandFadeTime).SetEase(Ease.Linear))
                .SetAutoKill(false)
                .SetLink(gameObject)
                .Pause();
        }

        public void SetCommand(CommandSession command)
        {
            _commandText.text = string.IsNullOrWhiteSpace(command?.Name) ? NoCommand : command.Name;
        }

        public void SetFocused(bool focused)
        {
            if (focused)
                _transition.PlayForward();
            else
                _transition.PlayBackwards();
        }
    }
}
