using UnityEngine;

namespace InGame.Common
{
    /// <summary>
    /// エフェクト全体のパーティクル再生速度をゲーム時間に合わせる。
    /// </summary>
    [DefaultExecutionOrder(AfterInput)]
    public sealed class GameTimeParticleEffect : MonoBehaviour
    {
        private const int AfterInput = 100;

        private ParticleSystem[] _particles;
        private float[] _baseSpeeds;
        private float _appliedTimeScale;

        private void Awake()
        {
            _particles = GetComponentsInChildren<ParticleSystem>(true);
            _baseSpeeds = new float[_particles.Length];
            for (int i = 0; i < _particles.Length; i++)
            {
                var main = _particles[i].main;
                main.useUnscaledTime = false;
                _baseSpeeds[i] = main.simulationSpeed;
            }

            ApplyTimeScale(GameTimer.TimeScale);
        }

        private void Update()
        {
            if (_appliedTimeScale != GameTimer.TimeScale)
                ApplyTimeScale(GameTimer.TimeScale);
        }

        private void ApplyTimeScale(float timeScale)
        {
            _appliedTimeScale = timeScale;
            for (int i = 0; i < _particles.Length; i++)
            {
                if (_particles[i] == null)
                    continue;

                // Unity が Time.deltaTime を使うため、倍率だけを掛けて GameTimer.DeltaTime に合わせる。
                var main = _particles[i].main;
                main.simulationSpeed = _baseSpeeds[i] * timeScale;
            }
        }
    }
}
