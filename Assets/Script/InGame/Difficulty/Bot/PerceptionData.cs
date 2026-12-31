using UnityEngine;

namespace InGame.Difficulty
{
    [CreateAssetMenu(fileName = "PerceptionData", menuName = "Scriptable Objects/Difficulty/PerceptionData")]
    public class PerceptionData : ScriptableObject
    {
        [SerializeField] private VisionSensorData _visionSensorData;
        [SerializeField] private TargetTrackerData _targetTrackerData;
        [SerializeField] private SoundSensorData _soundSensorData;

        public VisionSensorData VisionSensorData => _visionSensorData;
        public TargetTrackerData TargetTrackerData => _targetTrackerData;
        public SoundSensorData SoundSensorData => _soundSensorData;
    }
}