using UnityEngine;

namespace Title
{

    public class MainMenuControl : MonoBehaviour
    {
        [SerializeField] private TitlePanelNavigator _navigator;

        public void StartNewGame()
        {
            _navigator.PushPanel(TitlePanelType.DifficultySelection);
        }
    }
}
