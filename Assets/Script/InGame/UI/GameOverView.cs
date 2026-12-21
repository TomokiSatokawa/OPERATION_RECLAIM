using System.Threading;
using CoreKit.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// GameOver発生時に画面演出を再生するビュー。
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
        private GameManager _gameManager;
        private Sequence _sequence;
        private bool _isInitialized;
        private bool _hasStarted;

        private void Awake()
        {
            _isInitialized = ValidateReferences();
            if (!_isInitialized)
                return;

            ResetState();
        }

        private void OnEnable()
        {
            if (!_isInitialized || !_hasStarted)
                return;

            SubscribeToGameManager();
        }

        private void Start()
        {
            _hasStarted = true;

            if (_isInitialized)
                SubscribeToGameManager();
        }

        private void OnDisable()
        {
            if (_gameManager != null)
            {
                _gameManager.OnGameOver -= HandleGameOver;
                _gameManager = null;
            }

            _sequence?.Kill();
            _sequence = null;
        }

        /// <summary>
        /// ゲームオーバー演出を再生する。
        /// </summary>
        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            if (!_isInitialized)
                return;

            _sequence?.Kill();
            ResetState();
            _panel.OnActive();

            _sequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject)
                .Append(_backgroundGroup.DOFade(1f, _backgroundFadeDuration))
                .Append(_titleGroup.DOFade(1f, _titleDuration))
                .Join(_titleRect.DOScale(1f, _titleDuration).SetEase(Ease.OutBack))
                .Append(_titleRect.DOShakeAnchorPos(_shakeDuration, _shakeStrength))
                .Append(_guideGroup.DOFade(1f, _guideFadeDuration));

            await _sequence.ToUniTask(TweenCancelBehaviour.Kill, cancellationToken);
        }

        private bool ValidateReferences()
        {
            if (_panel == null || _backgroundGroup == null || _titleGroup == null || _guideGroup == null)
            {
                Debug.LogError("[GameOverView] 必要なUI参照が設定されていません");
                return false;
            }

            _titleRect = _titleGroup.transform as RectTransform;
            if (_titleRect == null)
            {
                Debug.LogError("[GameOverView] タイトルのRectTransformが見つかりません");
                return false;
            }

            return true;
        }

        private void ResetState()
        {
            _backgroundGroup.alpha = 0f;
            _titleGroup.alpha = 0f;
            _guideGroup.alpha = 0f;
            _titleRect.localScale = Vector3.one * _titleStartScale;
        }

        private void SubscribeToGameManager()
        {
            if (_gameManager != null)
                return;

            GameManager gameManager = GameManager.Instance;
            if (gameManager == null)
            {
                Debug.LogError("[GameOverView] GameManagerが見つかりません");
                return;
            }

            _gameManager = gameManager;
            _gameManager.OnGameOver += HandleGameOver;
        }

        private void HandleGameOver()
        {
            PlayAsync(destroyCancellationToken).Forget();
        }
    }
}
