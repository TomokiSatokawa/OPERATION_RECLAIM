//using System;
//using System.Collections.Generic;
//using Common.UI;
//using CoreKit.UI;
//using InGame.Ally;
//using InGame.Bot;
//using InGame.Bot.Perception;
//using InGame.Common;
//using InGame.Command;
//using InGame.Stage;
//using InGame.UI.Map;
//using UnityEngine;
//using UnityEngine.InputSystem;

//namespace InGame.UI.SquadCommand
//{
//    /// <summary>
//    /// マップ上のクリック位置を判定し、ラジアルメニューで選んだコマンドのピンをワールド座標に配置する
//    /// </summary>
//    public class CommandPointSelector : MonoBehaviour
//    {
//        [SerializeField] private RectTransform _rect;
//        [SerializeField] private RectTransform _mapRect;
//        [SerializeField] private CommandCameraControl _commandCamera;
//        [SerializeField] private StageLayerProvider _layerProvider;
//        [SerializeField] private HoverChecker _hoverChecker;
//        [SerializeField] private AllySelector _allySelector;
//        [SerializeField] private RadialMenu _radialMenu;
//        [SerializeField] private MapPinManager _mapPinManager;
//        [SerializeField] private PinData _pinData;
//        [SerializeField] private Camera _mapCamera;

//        private AllyCommandData[] _commands;
//        public event Action<int, CommandSession> OnSelectCommand;

//        private Camera _uiCamera;
//        private Vector3 _selectWorldPosition;
//        private bool _hasSelectPoint;

//        private void Start()
//        {
//            Canvas canvas = _rect.GetComponentInParent<Canvas>().rootCanvas;
//            _uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

//            _radialMenu.OnClick += OnCommandSelect;
//        }

//        public void Initialize(AllyCommandData[] allyCommands)
//        {
//            _commands = allyCommands ?? Array.Empty<AllyCommandData>();

//            //RadialMenuのOptionを作成
//            var options = new RadialMenu.Option[_commands.Length];

//            for (int i = 0; i < _commands.Length; i++)
//            {
//                options[i] = new()
//                {
//                    Icon = _commands[i].Icon,
//                    Name = _commands[i].Name,
//                    Type = _commands[i].Type.ToString(),
//                };
//            }

//            _radialMenu.Options = options;
//        }

//        private void Update()
//        {
//            //Map上がクリックされた
//            if (InputService.UI.Click.Down && _hoverChecker.IsHovering)
//            {
//                _hasSelectPoint = false;
//                Vector2 screenPoint = Mouse.current.position.ReadValue();

//                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, screenPoint, _uiCamera, out Vector2 localPoint))
//                {
//                    return;
//                }

//                _radialMenu.Panel.Rect.anchoredPosition = localPoint;
//                _radialMenu.Panel.OnActive();

//                // Map画像内の座標をカメラのビューポート座標に変換する
//                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_mapRect, screenPoint, _uiCamera, out Vector2 mapLocalPoint))
//                {
//                    return;
//                }

//                // クリックした瞬間にワールド座標を確定させる
//                Vector2 viewport = Rect.PointToNormalized(_mapRect.rect, mapLocalPoint);
//                Ray ray = _mapCamera.ViewportPointToRay(new Vector3(viewport.x, viewport.y, 0f));
//                Plane plane = new Plane(Vector3.up, new Vector3(0f, GetDepth(), 0f));

//                _hasSelectPoint = plane.Raycast(ray, out float distance);
//                if (_hasSelectPoint)
//                {
//                    _selectWorldPosition = ray.GetPoint(distance);
//                }
//            }
//        }

//        private void OnDestroy()
//        {
//            _radialMenu.OnClick -= OnCommandSelect;
//        }

//        private void OnCommandSelect(int index)
//        {
//            _radialMenu.Panel.OnHidden();

//            if (index == -1 || !_hasSelectPoint)
//                return;

//            PinData commandPinData = CreateCommandPinData(index);
//            MapPinBase trackingData = commandPinData != null
//                ? MapPinRegistry.RegisterPin(commandPinData, _selectWorldPosition)
//                : null;
//            var command = new CommandSession(_selectWorldPosition);

//            if (trackingData != null)
//                command.OnFinish += () => MapPinRegistry.TryUnregisterPin(trackingData);

//            OnSelectCommand?.Invoke(index, command);
//        }

//        private PinData CreateCommandPinData(int commandIndex)
//        {
//            if (_pinData == null)
//            {
//                Debug.LogError("[CommandPointSelector] 指示ピンのPinDataが設定されていません。");
//                return null;
//            }

//            return new PinData
//            {
//                Image = _pinData.Image,
//                Color = _pinData.Color,
//                Size = _pinData.Size,
//                PinInfo = BuildCommandPinInfo(commandIndex)
//            };
//        }

//        private string BuildCommandPinInfo(int commandIndex)
//        {
//            if (_commands == null || commandIndex < 0 || commandIndex >= _commands.Length)
//                return string.Empty;

//            AllyCommandData command = _commands[commandIndex];
//            if (command == null || string.IsNullOrWhiteSpace(command.Name) || _allySelector == null)
//                return string.Empty;

//            var targetInfos = new List<string>();
//            var trackedEnemies = new HashSet<CharacterContext>();
//            IReadOnlyList<Transform> selectedAllies = _allySelector.GetCurrentSelectAlly();

//            foreach (Transform ally in selectedAllies)
//            {
//                if (ally == null)
//                    continue;

//                BotController botController = ally.GetComponent<BotController>();
//                PerceptionSystem perception = botController != null ? botController.Perception : null;
//                if (perception == null)
//                    continue;

//                foreach (var trackingEntry in perception.TargetTracker)
//                {
//                    if (trackingEntry.Key is not TrackingTarget trackingTarget
//                        || trackingEntry.Value == null
//                        || trackingTarget.IsDestroyed)
//                    {
//                        continue;
//                    }

//                    bool isVisible = perception.CheckTargetVisibility(trackingTarget);
//                    bool isTracked = trackingEntry.Value.HasPrediction() && trackingEntry.Value.IsRangePredictionTime();
//                    if (!isVisible && !isTracked)
//                        continue;

//                    CharacterContext enemy = trackingTarget.Target;
//                    if (enemy == null || enemy.TeamType != TeamType.Enemy || !trackedEnemies.Add(enemy))
//                        continue;

//                    targetInfos.Add($"{enemy.Name}-{command.Name}");
//                }
//            }

//            return string.Join("、", targetInfos);
//        }

//        private float GetDepth()
//        {
//            return _commandCamera.IsSecondFloor ? _layerProvider.SecondFloorY : _layerProvider.FirstFloorY;
//        }
//    }
//}
