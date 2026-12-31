using CoreKit.UI;
using InGame.Stage;
using InGame.Stage.SurveillanceCamera;
using InGame.UI;
using InGame.UI.Map;
using InGame.UI.SquadCommand;
using R3;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.Quest
{
    /// <summary>
    /// クエストの操作を監視し、進行と切り替えを管理するクラス
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        private const string StartIndexKey = "QuestIndex";

        [SerializeField] private QuestData[] _questDatas;
        [SerializeField] private Transform _player;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private float _completeDistance;
        [SerializeField] private float _completeInputDuration;
        [SerializeField] private PinData _pinData;
        [SerializeField] private QuestPinControl _pinControl;
        [Header("イベント用参照")]
        [SerializeField] private PanelControl _commandWindow;
        [SerializeField] private AllySelector _allySelector;
        [SerializeField] private Button _moveCommandButton;
        [SerializeField] private CommandSelector _commandSelector;
        [SerializeField] private SurveillanceCameraControl _surveillanceCameraControl;
        [SerializeField] private SecuritySwitch _securitySwitch;
        [SerializeField] private LaserDeactivationZone _laserDeactivationZone;

        private readonly QuestProgress _progress = new();
        private readonly QuestEventBuffer _eventBuffer = new();
        private readonly ReactiveProperty<QuestData> _onNextQuest = new(null);
        private MapPinBase _questPin;
        private int _currentIndex;
        private float _initialDistance;
        private bool _isRunning;
        private bool _wasCommandWindowOpen;
        private bool _hasUpdated;
        private QuestPinView _createPinView;

        public ReadOnlyReactiveProperty<QuestData> OnNextQuest => _onNextQuest;
        public float Progress => _onNextQuest.Value != null &&
            _onNextQuest.Value.CompleteEvent == QuestCompleteEvent.Distance
            ? GetDistanceProgress()
            : _progress.Normalized;
        public int CurrentCount => _progress.Count;
        public int RequiredCount => _progress.RequiredCount;
        public bool ShowProgress => _isRunning && HasProgress(_onNextQuest.Value);
        public float RemainingDistance => _player != null && _onNextQuest.Value != null
            ? Vector3.Distance(_player.position, _onNextQuest.Value.Position)
            : 0f;

        private void Start()
        {
            if (!HasValidConfiguration()) return;

            _movement.OnCrouched += OnCrouched;
            _allySelector.OnSelect += OnAllySelected;
            _moveCommandButton.onClick.AddListener(OnCommandSelected);
            _commandSelector.OnPositionSelect += OnDestinationSelected;
            _surveillanceCameraControl.OnBreak += OnSecurityCameraBraked;
            if (_securitySwitch != null) _securitySwitch.OnInteract += OnSecuritySwitchOff;
            if (_laserDeactivationZone != null) _laserDeactivationZone.OnDeactivated += OnLaserZoneDeactivated;

            _isRunning = true;
            StartQuest(PlayerPrefs.GetInt(StartIndexKey, 0));
        }

        private void Update()
        {
            if (!_isRunning) return;

            if (_player == null)
            {
                Debug.LogError("[Quest] プレイヤー参照が失われたため、Questを停止します。", this);
                StopQuest();
                return;
            }

            if (_createPinView != null)
            {
                _createPinView.UpdateDistance(RemainingDistance);
            }

            QuestData quest = _onNextQuest.Value;
            if (!_hasUpdated)
            {
                // MapPinManagerのStartで登録通知を購読した後に初回のPinを登録する。
                _hasUpdated = true;
                if (quest.IsPinEnabled) RegisterQuestPin(quest.Position);
            }

            switch (quest.CompleteEvent)
            {
                case QuestCompleteEvent.Distance:
                    if (RemainingDistance <= _completeDistance) StartQuest(_currentIndex + 1);
                    return;
                case QuestCompleteEvent.Move:
                    if (InputService.Player.Move.Value.sqrMagnitude > 0f) _progress.AddTime(Time.deltaTime);
                    break;
                case QuestCompleteEvent.Dash:
                    if (_movement.IsRun) _progress.AddTime(Time.deltaTime);
                    break;
                case QuestCompleteEvent.Look:
                    if (InputService.Player.Look.Value.sqrMagnitude > 0f) _progress.AddTime(Time.deltaTime);
                    break;
                case QuestCompleteEvent.Crouch:
                case QuestCompleteEvent.AllySelected:
                case QuestCompleteEvent.CommandSelected:
                case QuestCompleteEvent.DestinationSelected:
                case QuestCompleteEvent.BrakedSecurityCamera:
                case QuestCompleteEvent.SecuritySwitchOff:
                case QuestCompleteEvent.LaserZoneDeactivated:
                    break;
                case QuestCompleteEvent.Attack:
                    if (InputService.Player.Attack.Down) _progress.AddCount();
                    break;
                case QuestCompleteEvent.Reload:
                    if (InputService.Player.Reload.Down) _progress.AddCount();
                    break;
                case QuestCompleteEvent.Interact:
                    if (InputService.Player.Interact.Down) _progress.AddCount();
                    break;
                case QuestCompleteEvent.CommandWindowOpened:
                    bool isOpen = _commandWindow.IsActive;
                    if (isOpen && !_wasCommandWindowOpen) _progress.AddCount();
                    _wasCommandWindowOpen = isOpen;
                    break;
                default:
                    Debug.LogError($"[Quest] 未対応の完了条件です: {quest.CompleteEvent}", this);
                    StartQuest(_currentIndex + 1);
                    return;
            }

            if (_progress.IsComplete) StartQuest(_currentIndex + 1);

        }

        private void OnDisable()
        {
            PlayerPrefs.SetInt(StartIndexKey, _currentIndex);
        }

        private void StartQuest(int index)
        {
            RemoveQuestPin();
            for (int questIndex = index; questIndex < _questDatas.Length; questIndex++)
            {
                QuestData quest = _questDatas[questIndex];
                if (quest == null)
                {
                    Debug.LogError($"[Quest] Questデータが未設定です。index: {questIndex}", this);
                    continue;
                }

                _currentIndex = questIndex;
                _progress.Reset(_completeInputDuration, quest.RequiredCount);
                _progress.AddCount(_eventBuffer.Consume(quest.CompleteEvent, quest.RequiredCount));
                _initialDistance = quest.CompleteEvent == QuestCompleteEvent.Distance
                    ? Vector3.Distance(_player.position, quest.Position)
                    : 0f;
                _wasCommandWindowOpen = _commandWindow.IsActive;
                if (_hasUpdated && quest.IsPinEnabled) RegisterQuestPin(quest.Position);
                _onNextQuest.Value = quest;
                return;
            }

            StopQuest();
        }

        private void StopQuest()
        {
            _isRunning = false;
            RemoveQuestPin();
            _onNextQuest.Value = null;
        }

        private void RegisterQuestPin(Vector3 position)
        {
            if (_pinData == null)
            {
                Debug.LogError("[Quest] PinDataが設定されていません。", this);
                return;
            }

            PinData questPinData = new()
            {
                Image = _pinData.Image,
                Color = _pinData.Color,
                Size = _pinData.Size,
                PinInfo = _pinData.PinInfo,
                PlayAppearAnimation = true
            };
            _questPin = MapPinRegistry.RegisterPin(questPinData, position);
            _createPinView = _pinControl.CreatePin(position);
        }

        private void RemoveQuestPin()
        {
            if (_createPinView != null)
            {
                _pinControl.DeletePin(_createPinView);
                _createPinView = null;
            }

            if (_questPin == null) return;

            MapPinRegistry.TryUnregisterPin(_questPin);
            _questPin = null;
        }

        private void RecordEvent(QuestCompleteEvent questEvent)
        {
            if (!_isRunning || _onNextQuest.Value == null) return;

            if (_onNextQuest.Value.CompleteEvent == questEvent)
            {
                _progress.AddCount();
                return;
            }

            if (HasFutureQuest(questEvent)) _eventBuffer.Record(questEvent);
        }

        private bool HasFutureQuest(QuestCompleteEvent questEvent)
        {
            for (int index = _currentIndex + 1; index < _questDatas.Length; index++)
            {
                QuestData quest = _questDatas[index];
                if (quest != null && quest.CompleteEvent == questEvent) return true;
            }

            return false;
        }

        private void OnCrouched() => RecordEvent(QuestCompleteEvent.Crouch);
        private void OnAllySelected() => RecordEvent(QuestCompleteEvent.AllySelected);
        private void OnCommandSelected() => RecordEvent(QuestCompleteEvent.CommandSelected);
        private void OnDestinationSelected() => RecordEvent(QuestCompleteEvent.DestinationSelected);
        private void OnSecurityCameraBraked() => RecordEvent(QuestCompleteEvent.BrakedSecurityCamera);
        private void OnSecuritySwitchOff() => RecordEvent(QuestCompleteEvent.SecuritySwitchOff);
        private void OnLaserZoneDeactivated() => RecordEvent(QuestCompleteEvent.LaserZoneDeactivated);

        private void OnDestroy()
        {
            RemoveQuestPin();
            if (_movement != null) _movement.OnCrouched -= OnCrouched;
            if (_allySelector != null) _allySelector.OnSelect -= OnAllySelected;
            if (_moveCommandButton != null) _moveCommandButton.onClick.RemoveListener(OnCommandSelected);
            if (_commandSelector != null) _commandSelector.OnPositionSelect -= OnDestinationSelected;
            if (_surveillanceCameraControl != null) _surveillanceCameraControl.OnBreak -= OnSecurityCameraBraked;
            if (_securitySwitch != null) _securitySwitch.OnInteract -= OnSecuritySwitchOff;
            if (_laserDeactivationZone != null) _laserDeactivationZone.OnDeactivated -= OnLaserZoneDeactivated;
            _onNextQuest.Dispose();
        }

        private bool HasValidConfiguration()
        {
            if (_player == null || _movement == null || _commandWindow == null ||
                _allySelector == null || _moveCommandButton == null || _commandSelector == null)
            {
                Debug.LogError("[Quest] クエストの参照が設定されていません。", this);
                return false;
            }

            if (_questDatas == null || _questDatas.Length == 0)
            {
                Debug.LogError("[Quest] Questデータが設定されていません。", this);
                return false;
            }

            if (float.IsNaN(_completeDistance) || float.IsInfinity(_completeDistance) || _completeDistance < 0f ||
                float.IsNaN(_completeInputDuration) || float.IsInfinity(_completeInputDuration) || _completeInputDuration <= 0f)
            {
                Debug.LogError($"[Quest] 完了条件が不正です。距離: {_completeDistance}, 秒数: {_completeInputDuration}", this);
                return false;
            }

            return true;
        }

        private float GetDistanceProgress()
        {
            float travelDistance = _initialDistance - _completeDistance;
            if (travelDistance <= 0f) return 1f;

            return Mathf.Clamp01((_initialDistance - RemainingDistance) / travelDistance);
        }

        private static bool HasProgress(QuestData quest)
        {
            if (quest == null) return false;
            if (quest.IsCountQuest) return quest.RequiredCount > 1;

            switch (quest.CompleteEvent)
            {
                case QuestCompleteEvent.Distance:
                case QuestCompleteEvent.Move:
                case QuestCompleteEvent.Dash:
                case QuestCompleteEvent.Look:
                    return true;
                default:
                    return false;
            }
        }
    }
}
