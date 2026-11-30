using Common.UI;
using CoreKit.SceneLoading;
using Cysharp.Threading.Tasks;
using InGame.UI.Map;
using UnityEngine;

namespace InGame
{

    public class GameManager : SingletonMonoBehaviour<GameManager>
    {
        [SerializeField] private FadeImageControl _fade;
        [SerializeField] private string _resultSceneName;
        private void Start()
        {
            MousePointerControl.Locked();
        }

        private void OnDestroy()
        {
            MapPinRegistry.Dispose();
        }

        public async void GameClear()
        {
            var fade = _fade.FadeOut();
            var scene = SceneLoader.LoadAsync(_resultSceneName);

            await UniTask.WhenAll(fade, scene);
            await SceneLoader.TryMoveSceneAsync();
        }
    }
}