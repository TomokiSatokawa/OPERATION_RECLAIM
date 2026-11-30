using System.Security.Cryptography;
using System.Threading;
using CoreKit.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using InGame.Player.Motion;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// プレイヤー死亡時のGameOver演出を再生する。
    /// </summary>
    public class GameOverView : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] private PanelControl _panel;
        [SerializeField] private CanvasGroup _backgroundGroup;
        [SerializeField] private CanvasGroup _titleGroup;
        [SerializeField] private CanvasGroup _guideGroup;

        [Header("演出設定")]
        [SerializeField] private float _backgroundFadeDuration = 0.8f;
        [SerializeField] private float _titleStartScale = 2f;
        [SerializeField] private float _titleDuration = 0.5f;
        [SerializeField] private float _shakeDuration = 0.3f;
        [SerializeField] private float _shakeStrength = 30f;
        [SerializeField] private float _guideFadeDuration = 0.5f;

        private RectTransform _titleRect;
        private Sequence _sequence;

        private void Awake()
        {
            if (_backgroundGroup == null || _titleGroup == null || _guideGroup == null)
            {
                Debug.LogError("[GameOverView] CanvasGroupが設定されていません");
                return;
            }

            _titleRect = (RectTransform)_titleGroup.transform;
            ResetState();
        }

        private void Start()
        {
            GameManager.Instance.OnGameOver += () => PlayAsync(destroyCancellationToken).Forget();
        }

        /// <summary>
        /// GameOver演出を再生し、完了まで待機する。
        /// </summary>
        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            _panel.OnActive();
            _sequence?.Kill();
            ResetState();

            _sequence = DOTween.Sequence()
                .SetUpdate(true) // Time.timeScale = 0 でも再生する
                .SetLink(gameObject)
                .Append(_backgroundGroup.DOFade(1f, _backgroundFadeDuration))
                .Append(_titleGroup.DOFade(1f, _titleDuration))
                .Join(_titleRect.DOScale(1f, _titleDuration).SetEase(Ease.OutBack))
                .Append(_titleRect.DOShakeAnchorPos(_shakeDuration, _shakeStrength))
                .Append(_guideGroup.DOFade(1f, _guideFadeDuration));

            await _sequence.ToUniTask(TweenCancelBehaviour.Kill, cancellationToken);
        }

        private void ResetState()
        {
            _backgroundGroup.alpha = 0f;
            _titleGroup.alpha = 0f;
            _guideGroup.alpha = 0f;
            _titleRect.localScale = Vector3.one * _titleStartScale;
        }
    }
}