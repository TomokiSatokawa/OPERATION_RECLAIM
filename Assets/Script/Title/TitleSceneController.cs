using System;
using Common.UI;
using CoreKit.SceneLoading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Title
{
    /// <summary>
    /// タイトル画面のプレイ操作とインゲームへのシーン遷移を管理するクラス
    /// </summary>
    public class TitleSceneController : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private FadeImageControl _fade;
        [SerializeField] private string _inGameSceneName = "InGame";

        private bool _isSceneChanging;

        private void Awake()
        {
            if (_playButton == null || _fade == null)
            {
                Debug.LogError("[Title] プレイボタンまたはフェードが設定されていません。");
                enabled = false;
                return;
            }

            _playButton.onClick.AddListener(Play);
        }

        private void OnDestroy()
        {
            if (_playButton != null)
                _playButton.onClick.RemoveListener(Play);
        }

        public void Play()
        {
            TransitionToInGameAsync().Forget();
        }

        private async UniTask TransitionToInGameAsync()
        {
            if (_isSceneChanging)
                return;

            _isSceneChanging = true;
            bool sceneMoved = false;

            try
            {
                UniTask fade = _fade.FadeOut();

                await fade;
                UniTask scene = SceneLoader.LoadAsync(_inGameSceneName);
                await scene;
                sceneMoved = await SceneLoader.TryMoveSceneAsync();
            }
            catch (Exception exception)
            {
                Debug.LogError($"[Title] インゲームへのシーン遷移に失敗しました: {exception}");
            }
            finally
            {
                if (!sceneMoved)
                    _isSceneChanging = false;
            }
        }
    }
}
