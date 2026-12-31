using UnityEngine;

namespace InGame.Difficulty
{
    [System.Serializable]
    public class SoundSensorData
    {
        [SerializeField] private float _validDuration;
        [SerializeField] private float _cancelDistance;

        public float ValidDuration => _validDuration;
        public float CancelDistance => _cancelDistance;
    }
}
