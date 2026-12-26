using CoreKit.UI;
using InGame.UI.SquadCommand;
using R3;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.Quest
{
    /// <summary>
    /// Questの進行と完了判定を管理するクラス
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        [SerializeField] private QuestData[] _questDatas;
        [SerializeField] private Transform _player;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private float _completeDistance;
        [SerializeField] private float _completeInputDuration;
        [Header("イベント用参照")]
        [SerializeField] private PanelControl _commandWindow;
        [SerializeField] private AllySelector _allySelector;
        [SerializeField] private Button _moveCommandButton;
        [SerializeField] private CommandSelector _commandSelector;

        private int _currentIndex;
        private float _inputTimer;
        private bool _isRunning;

        //イベント用bool
        private bool _allySelected;
        private bool _moveCommandSelected;
        private bool _commandPositionSelected;

        private readonly ReactiveProperty<QuestData> _onNextQuest = new(null);

        public ReadOnlyReactiveProperty<QuestData> OnNextQuest => _onNextQuest;

        private void Start()
        {
            if (!HasValidConfiguration()) return;

            _isRunning = true;
            StartQuest(0);

            _allySelector.OnSelect += () => _allySelected = true;
            _moveCommandButton.onClick.AddListener(() => _moveCommandSelected = true);
            _commandSelector.OnPositionSelect += () => _commandPositionSelected = true;

            InitializeEventFlag();
        }

        private void InitializeEventFlag()
        {
            _allySelected = false;
            _moveCommandSelected = false;
            _commandPositionSelected = false;
        }

        private void Update()
        {
            if (!_isRunning) return;

            QuestData currentQuest = _onNextQuest.Value;
            if (currentQuest == null)
            {
                _isRunning = false;
                return;
            }

            if (_player == null)
            {
                Debug.LogError("[Quest] プレイヤー参照が失われたため、Questを停止します。", this);
                StopQuest();
                return;
            }

            switch (currentQuest.CompleteEvent)
            {
                case QuestCompleteEvent.Distance:
                    if (CheckTargetDistance(currentQuest.Position)) StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.Move:
                    if (InputService.Player.Move.Value.magnitude > 0 && UpdateInputTimer())
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.Dash:
                    if (_movement.IsRun && UpdateInputTimer())
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.Look:
                    if (InputService.Player.Look.Value.magnitude > 0 && UpdateInputTimer())
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.Crouch:
                    if (InputService.Player.Crouching.Down)
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.Attack:
                    if (InputService.Player.Attack.Down)
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.Reload:
                    if (InputService.Player.Reload.Down)
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.Interact:
                    if (InputService.Player.Interact.Down)
                        StartQuest(_currentIndex + 1);
                    break;
                case QuestCompleteEvent.CommandWindowOpened:
                    if (_commandWindow.IsActive)
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.AllySelected:
                    if (_allySelected)
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.CommandSelected:
                    if(_moveCommandSelected)
                        StartQuest(_currentIndex + 1);
                    break;

                case QuestCompleteEvent.DestinationSelected:
                    if (_commandPositionSelected)
                        StartQuest(_currentIndex + 1);
                    break;

                default:
                    Debug.LogError($"[Quest] 未対応の完了条件です: {currentQuest.CompleteEvent}", this);
                    StartQuest(_currentIndex + 1);
                    break;
            }
        }

        private bool UpdateInputTimer()
        {
            _inputTimer += Time.deltaTime;

            return _inputTimer >= _completeInputDuration;
        }

        private bool HasValidConfiguration()
        {
            if (_player == null)
            {
                Debug.LogError("[Quest] プレイヤー参照が設定されていません。", this);
                return false;
            }

            if (_questDatas == null || _questDatas.Length == 0)
            {
                Debug.LogError("[Quest] Questデータが設定されていません。", this);
                return false;
            }

            if (float.IsNaN(_completeDistance) || float.IsInfinity(_completeDistance) || _completeDistance < 0f)
            {
                Debug.LogError($"[Quest] 完了距離が不正です: {_completeDistance}", this);
                return false;
            }

            return true;
        }

        private bool CheckTargetDistance(Vector3 position)
        {
            float completeDistanceSquared = _completeDistance * _completeDistance;
            return (position - _player.position).sqrMagnitude <= completeDistanceSquared;
        }

        private void StartQuest(int index)
        {
            for (int questIndex = index; questIndex < _questDatas.Length; questIndex++)
            {
                QuestData questData = _questDatas[questIndex];
                if (questData == null)
                {
                    Debug.LogError($"[Quest] Questデータが未設定です。index: {questIndex}", this);
                    continue;
                }

                _currentIndex = questIndex;
                _onNextQuest.Value = questData;

                _inputTimer = 0;
                return;
            }

            StopQuest();

            InitializeEventFlag();
        }

        private void StopQuest()
        {
            _isRunning = false;
            _onNextQuest.Value = null;
        }
    }
}
