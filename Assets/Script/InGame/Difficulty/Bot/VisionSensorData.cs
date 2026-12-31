using UnityEngine;

namespace InGame.Difficulty
{
    [System.Serializable]
    public class VisionSensorData
    {
        [Header("Ž‹”FŠî–{î•ñ")]
        [SerializeField] private float _visionDistance = 50;
        [SerializeField, Range(0f, 180f)] private float _fieldOfView = 120f;
        [SerializeField] private LayerMask _obstacleLayer;

        [Header("”FŽ¯ŽžŠÔ")]
        [SerializeField] private float _detectionDuration = 0.5f;
        [SerializeField, Min(0.0001f)] private float _detectionRecoveryRate = 0.5f;

        [Header("•”ˆÊ")]
        [SerializeField] private float _headHeight;

        public float VisionDistance => _visionDistance;
        public float FieldOfView => _fieldOfView;
        public LayerMask ObstacleLayer => _obstacleLayer;
        public float DetectionDuration => _detectionDuration;
        public float DetectionRecoveryRate => _detectionRecoveryRate;
        public float HeadHeight => _headHeight;
    }
}