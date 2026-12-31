using InGame.Bot;
using UnityEngine;

namespace InGame.Difficulty
{
    [System.Serializable]
    public class TargetTrackerData
    {
        [SerializeField] private float _deleteDistance;
        [SerializeField] private TargetPredictionSettings _settings;

        public float DeleteDistance => _deleteDistance;
        public TargetPredictionSettings Settings => _settings;
    }
}