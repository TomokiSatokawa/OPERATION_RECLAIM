using System;
using System.Collections.Generic;
using CoreKit.UI;
using InGame.Bot;
using InGame.Bot.Perception;
using InGame.Common;
using InGame.UI.Map;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InGame.UI.SquadCommand
{
    /// <summary>
    /// 選択中の味方へのコマンドを受け付け、指示地点にピンを配置する
    /// </summary>
    public class CommandSelector : MonoBehaviour
    {
        [SerializeField] private RectTransform _rect;
        [SerializeField] private RectTransform _mapRect;
        [SerializeField] private HoverChecker _hoverChecker;
        [SerializeField] private AllySelector _allySelector;
        [SerializeField] private Texture2D _pinPointer;
        [SerializeField] private Color _pointerColor;
        [SerializeField] private Camera _mapCamera;
        [SerializeField] private Camera _uiCamera;
        [SerializeField] private PinData _pinData;
        [SerializeField] private float _depth;

        [Header("ピン情報に表示するコマンド名")]
        [SerializeField] private string _moveCommandName = "移動";
        [SerializeField] private string _followCommandName = "追従";
        [SerializeField] private string _soundCommandName = "陽動";
        [SerializeField] private string _retreatCommandName = "撤退";

        private Action<Vector3> _onSelectPosition;
        private SelectState _state = SelectState.Idle;

        public event Action<Type, CommandSession> OnSelect;

        private void Start()
        {
            Canvas canvas = _rect.GetComponentInParent<Canvas>().rootCanvas;
            _uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        }

        private void Update()
        {
            if (_state != SelectState.Position)
                return;

            if (TryGetSelectPosition(out var position))
            {
                _onSelectPosition?.Invoke(position);
                _state = SelectState.Idle;
                _onSelectPosition = null;
                MousePointerControl.SetTexture(null);
            }
        }

        public void MoveCommand()
        {
            if (!TrySelectCommand())
                return;

            ChangeState(typeof(AllyMovementState), _moveCommandName);
        }

        public void FollowCommand()
        {
            if (!TrySelectCommand())
                return;

            OnSelectPosition(typeof(AllyFollowState), Vector3.zero, _followCommandName);
        }

        public void SoundCommand()
        {
            if (!TrySelectCommand())
                return;

            ChangeState(typeof(AllySoundState), _soundCommandName);
        }

        public void OnRetreatCommand()
        {
            if (!TrySelectCommand())
                return;

            OnSelectPosition(typeof(AllyRetreatState), Vector3.zero, _retreatCommandName);
        }

        private bool TryGetSelectPosition(out Vector3 pos)
        {
            pos = Vector3.zero;

            //Map上がクリックされた
            if (!InputService.UI.Click.Down || !_hoverChecker.IsHovering)
                return false;

            Vector2 screenPoint = Mouse.current.position.ReadValue();

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, screenPoint, _uiCamera, out _))
                return false;

            // Map画像内の座標をカメラのビューポート座標に変換する
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_mapRect, screenPoint, _uiCamera, out Vector2 mapLocalPoint))
                return false;

            // クリックした瞬間にワールド座標を確定させる
            Vector2 viewport = Rect.PointToNormalized(_mapRect.rect, mapLocalPoint);
            Ray ray = _mapCamera.ViewportPointToRay(new Vector3(viewport.x, viewport.y, 0f));
            Plane plane = new Plane(Vector3.up, new Vector3(0f, _depth, 0f));

            if (!plane.Raycast(ray, out float distance))
                return false;

            pos = ray.GetPoint(distance);
            return true;
        }

        private void OnSelectPosition(Type type, Vector3 pos, string commandName)
        {
            PinData commandPinData = CreateCommandPinData(commandName);
            MapPinBase trackingData = commandPinData != null
                ? MapPinRegistry.RegisterPin(commandPinData, pos)
                : null;
            var commandSession = new CommandSession(pos);

            if (trackingData != null)
                commandSession.OnFinish += () => MapPinRegistry.TryUnregisterPin(trackingData);

            OnSelect?.Invoke(type, commandSession);
        }

        private void ChangeState(Type type, string commandName)
        {
            _onSelectPosition = pos => OnSelectPosition(type, pos, commandName);

            MousePointerControl.SetTexture(_pinPointer, _pointerColor, new Vector2(_pinPointer.width / 2f, _pinPointer.height));
            _state = SelectState.Position;
        }

        private bool TrySelectCommand()
        {
            if (_state != SelectState.Idle)
                return false;

            if (_allySelector.GetCurrentSelectAlly().Count <= 0)
                return false;

            return true;
        }

        private PinData CreateCommandPinData(string commandName)
        {
            if (_pinData == null)
            {
                Debug.LogError("[CommandSelector] 指示ピンのPinDataが設定されていません。");
                return null;
            }
            string info = BuildCommandPinInfo(commandName);

            var pinData = new PinData
            {
                Image = _pinData.Image,
                Color = _pinData.Color,
                Size = _pinData.Size,
                PinInfo =info
            };

            Debug.Log(pinData.PinInfo);

            return pinData;
        }

        private string BuildCommandPinInfo(string commandName)
        {
            if (string.IsNullOrWhiteSpace(commandName) || _allySelector == null)
                return string.Empty;

            string result = "";

            foreach(var ally in _allySelector.GetCurrentSelectAlly())
            {
                result += ally.gameObject.name;
            }

            result += "-" + commandName;
            return result;

            //var targetInfos = new List<string>();
            //var trackedEnemies = new HashSet<CharacterContext>();
            //IReadOnlyList<Transform> selectedAllies = _allySelector.GetCurrentSelectAlly();

            //foreach (Transform ally in selectedAllies)
            //{
            //    if (ally == null)
            //        continue;

            //    BotController botController = ally.GetComponent<BotController>();
            //    PerceptionSystem perception = botController != null ? botController.Perception : null;
            //    if (perception == null)
            //        continue;

            //    foreach (var trackingEntry in perception.TargetTracker)
            //    {
            //        if (trackingEntry.Key is not TrackingTarget trackingTarget
            //            || trackingEntry.Value == null
            //            || trackingTarget.IsDestroyed)
            //        {
            //            continue;
            //        }

            //        bool isVisible = perception.CheckTargetVisibility(trackingTarget);
            //        bool isTracked = trackingEntry.Value.HasPrediction() && trackingEntry.Value.IsRangePredictionTime();
            //        if (!isVisible && !isTracked)
            //            continue;

            //        CharacterContext enemy = trackingTarget.Target;
            //        if (enemy == null || enemy.TeamType != TeamType.Enemy || !trackedEnemies.Add(enemy))
            //            continue;

            //        targetInfos.Add($"{enemy.Name}-{commandName}");
            //    }
            //}

            //return string.Join("、", targetInfos);
        }

        private enum SelectState
        {
            Idle, Position
        }
    }
}