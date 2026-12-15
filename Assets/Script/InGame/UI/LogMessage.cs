using CoreKit.ObjectPool;
using InGame.Common;
using TMPro;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// 画面に表示するログメッセージを生成する
    /// </summary>
    public class LogMessage : MonoBehaviour
    {
        private static LogMessage _instance;

        [SerializeField] private PoolManager _poolManager;
        [SerializeField] private PoolObject _logPrefab;
        [SerializeField] private RectTransform _parent;
        [SerializeField] private Color _playerTeamColor = Color.cyan;
        [SerializeField] private Color _enemyTeamColor = Color.red;

        private void Awake()
        {
            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        public static void KillMessage(CharacterContext target, CharacterContext killer)
        {
            if (_instance == null)
            {
                Debug.LogError("[LogMessage] インスタンスが存在しないためメッセージを表示できません");
                return;
            }

            if (target == null || killer == null)
            {
                Debug.LogError($"[LogMessage] キャラクターがnullです target:{target} killer:{killer}");
                return;
            }

            string targetName = _instance.ColorizeName(target.Name, target.TeamType);
            string killerName = _instance.ColorizeName(killer.Name, killer.TeamType);
            _instance.CreateMessage($"{targetName}は{killerName}に撃たれた");
        }

        private void CreateMessage(string message)
        {
            var poolObject = _poolManager.Get(_logPrefab);
            if (poolObject == null)
            {
                Debug.LogError($"[LogMessage] Poolからログを取得できませんでした prefab:{_logPrefab}");
                return;
            }

            poolObject.transform.SetParent(_parent, false);

            var text = poolObject.GetCustomComponent<TextMeshProUGUI>();
            if (text == null)
            {
                Debug.LogError($"[LogMessage] TextMeshProUGUIが見つかりません prefab:{_logPrefab}");
                return;
            }

            text.text = message;
        }

        private string ColorizeName(string characterName, TeamType teamType)
        {
            string colorCode = ColorUtility.ToHtmlStringRGB(GetTeamColor(teamType));
            return $"<color=#{colorCode}>{characterName}</color>";
        }

        private Color GetTeamColor(TeamType teamType)
        {
            switch (teamType)
            {
                case TeamType.Player:
                    return _playerTeamColor;
                case TeamType.Enemy:
                    return _enemyTeamColor;
                default:
                    return Color.white;
            }
        }
    }
}