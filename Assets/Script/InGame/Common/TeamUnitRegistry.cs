using UnityEngine;

namespace InGame.Common
{
    public class TeamUnitRegistry : MonoBehaviour
    {
        [SerializeField] private TeamType _team;
        [SerializeField] private CharacterContext _characterContext;

        private void Awake()
        {
            TeamUnitDatabase.JoinUnit(_team, _characterContext);
        }

        public void ExitTeam()
        {
            TeamUnitDatabase.ExitUnit(_team, _characterContext);
        }
    }
}
 