using System;
using Common.UI;
using CoreKit.SceneLoading;
using Cysharp.Threading.Tasks;
using InGame.UI.KeyPrompt;
using InGame.UI.Map;
using UnityEngine;

namespace InGame
{

    public class GameManager : SingletonMonoBehaviour<GameManager>
    {
        [SerializeField] private FadeImageControl _fade;
        [SerializeField] private ResultView _resultView;
        [SerializeField] private string _inGameSceneName;
        [SerializeField] private string _resultSceneName;
        [SerializeField] private string _titleSceneName = "Title";

        public event Action OnGameOver; 
        private bool _isSceneChanging;

        private void Start()
        {
            GameTimer.TimeScale = 1f;
            MousePointerControl.Locked();
        }

        private void OnDestroy()
        {
            MapPinRegistry.Dispose();
        }

        public async void GameClear()
        {
            PlayerManager playerManager = PlayerManager.Instance;
            if (playerManager == null)
            {
                Debug.LogError("[GameManager] リザルト表示時にPlayerManagerが見つかりません。");
            }
            else
            {
                playerManager.SetPlayerStatus(PlayerManager.PlayerStatus.UIOperation);
            }

            MousePointerControl.Free();
            _resultView.ShowResult();
        }

        private async UniTask FadeChange(string sceneName)
        {
            if (_isSceneChanging)
                return;

            _isSceneChanging = true;
            var sceneMoved = false;

            try
            {
                var fade = _fade.FadeOut();
                var scene = SceneLoader.LoadAsync(sceneName);

                await UniTask.WhenAll(fade, scene);
                sceneMoved = await SceneLoader.TryMoveSceneAsync();
            }
            finally
            {
                // Keep the transition lock only after a successful scene activation.
                // If loading fails, the player can try again.
                if (!sceneMoved)
                    _isSceneChanging = false;
            }
        }

        public void GameOver()
        {
            OnGameOver?.Invoke();
        }

        public async void ReTry()
        {
            await FadeChange(_inGameSceneName);
        }

        public async void ReturnToTitle()
        {
            await FadeChange(_titleSceneName);
        }
    }
}
