using InGame.Common;
using UnityEngine;

namespace InGame.Bot.Perception
{
    [System.Serializable]
    public class PerceptionBaseData
    {
        [SerializeField] private TeamType _targetTeam;
        [SerializeField] private CharacterContext _characterContext;
        [SerializeField] private Transform _botTransform;

        public CharacterContext CharacterContext => _characterContext;
        public TeamType TargetTeam => _targetTeam;
        public Transform BotTransform => _botTransform;
    }
}
