using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace InGame.Player
{
    /// <summary>
    /// メインカメラの更新後にプレイヤーと装備の表示をまとめて調整する。
    /// </summary>
    public sealed class PlayerCameraFade : MonoBehaviour
    {
        [SerializeField] private CinemachineBrain _brain;
        [SerializeField] private CapsuleCollider _body;
        [SerializeField] private Transform _modelRoot;
        [SerializeField, Min(0f)] private float _fadeStartDistance = 1.1f;
        [SerializeField, Min(0f)] private float _invisibleDistance = 0.6f;
        [SerializeField, Min(0f)] private float _fadeDuration = 0.12f;

        private readonly List<PlayerFadeRenderer> _renderers = new();
        private readonly CameraFadeOpacity _opacity = new();

        private void OnEnable()
        {
            CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdated);
        }

        private void Start()
        {
            if (_brain == null || _body == null || _modelRoot == null || _fadeStartDistance <= _invisibleDistance)
            {
                Debug.LogError($"[PlayerCameraFade] 設定が不正です。Brain={_brain}, Body={_body}, Model={_modelRoot}, 開始={_fadeStartDistance}, 透明={_invisibleDistance}", this);
                enabled = false;
                return;
            }

            // RifleEquipperのStartで生成された武器もモデル配下に含まれる。
            foreach (Renderer target in _modelRoot.GetComponentsInChildren<Renderer>(true))
            {
                if (target is SkinnedMeshRenderer || target is MeshRenderer)
                    _renderers.Add(new PlayerFadeRenderer(target));
            }
        }

        private void OnDisable()
        {
            CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdated);
            _opacity.Reset();
            foreach (PlayerFadeRenderer renderer in _renderers)
                renderer.SetOpacity(_opacity.Value);
        }

        private void OnDestroy()
        {
            foreach (PlayerFadeRenderer renderer in _renderers)
                renderer.Dispose();
        }

        private void OnCameraUpdated(CinemachineBrain brain)
        {
            if (brain != _brain || _renderers.Count == 0 || _body == null)
                return;

            Vector3 position = brain.transform.position;
            float distance = _body.enabled
                ? Vector3.Distance(position, _body.ClosestPoint(position))
                : _fadeStartDistance;
            if (!_opacity.Tick(distance, _invisibleDistance, _fadeStartDistance, _fadeDuration, Time.deltaTime))
                return;

            foreach (PlayerFadeRenderer renderer in _renderers)
                renderer.SetOpacity(_opacity.Value);
        }
    }
}
