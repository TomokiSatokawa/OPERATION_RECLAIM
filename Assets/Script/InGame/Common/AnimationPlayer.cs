using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using InGame.Player.Motion;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Animations.Rigging;
using UnityEngine.Playables;

namespace Common.Motion
{
    /// <summary>
    /// PlayableGraphを使ってキャラクターのアニメーション再生を管理するクラス。
    /// 立ち/しゃがみの移動ブレンドと、上半身などのレイヤーに対する単発アニメーション再生を担当する。
    /// </summary>
    [DefaultExecutionOrder(2000)]
    public class AnimationPlayer : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private RigBuilder _rigBuilder;
        [SerializeField] private AnimationContainer _container;
        [SerializeField] private StateMotionData _stateMotionData;
        [SerializeField] private BlendData _baseBlend;
        [SerializeField] private MotionType _startMotionType;
        [SerializeField] private MotionType _crouchingMotionType;

        private CancellationTokenSource _topLayerToken;
        private AnimationPlaybackState _currentPlayOneShot;

        private BlendMixer _horizontalBlend;
        private BlendMixer _verticalBlend;
        private BlendMixer _axisBlend;
        private BlendMixer _crouchHorizontalBlend;
        private BlendMixer _crouchVerticalBlend;
        private BlendMixer _crouchAxisBlend;
        private BlendMixer _stanceBlend;
        private StateMotionData.MotionGroup _currentGroup;
        private StateMotionData.MotionGroup _crouchGroup;
        private bool _isCrouching;
        private AnimationClipPlayable _walkForwardPlayable;
        private AnimationClipPlayable _walkRightPlayable;
        private AnimationClipPlayable _walkLeftPlayable;
        private AnimationClipPlayable _walkBackPlayable;
        private AnimationClipPlayable _runPlayable;
        private float _walkPlaybackSpeed = 1f;
        private float _runPlaybackSpeed = 1f;

        private enum AnimationLayer
        {
            Base, TopLayer
        }

        private PlayableGraph _graph;
        private AnimationLayerMixerPlayable _layerMixer;
        private AnimationMixerPlayable _horizontalMixer;
        private AnimationMixerPlayable _verticalMixer;
        private AnimationMixerPlayable _axisMixer;
        private AnimationMixerPlayable _crouchHorizontalMixer;
        private AnimationMixerPlayable _crouchVerticalMixer;
        private AnimationMixerPlayable _crouchAxisMixer;
        private AnimationMixerPlayable _stanceMixer;

        protected virtual void Start()
        {
            _container.Initialize();

            _graph = PlayableGraph.Create($"PlayerAnimation {transform.root.gameObject.name}");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);

            //レイヤーミキサー
            _layerMixer = AnimationLayerMixerPlayable.Create(_graph, Enum.GetNames(typeof(AnimationLayer)).Length);

            //OutPut処理
            var output = AnimationPlayableOutput.Create(_graph, "AnimationOutput", _animator);
            output.SetSourcePlayable(_layerMixer);

            //移動ミキサー(立ち)
            _axisMixer = AnimationMixerPlayable.Create(_graph, 2);
            _horizontalMixer = AnimationMixerPlayable.Create(_graph, 3);
            _verticalMixer = AnimationMixerPlayable.Create(_graph, 4);

            //移動ミキサー(しゃがみ)。しゃがみにRunは無いので前後も3入力
            _crouchAxisMixer = AnimationMixerPlayable.Create(_graph, 2);
            _crouchHorizontalMixer = AnimationMixerPlayable.Create(_graph, 3);
            _crouchVerticalMixer = AnimationMixerPlayable.Create(_graph, 4);

            //立ち/しゃがみ切り替えミキサー
            _stanceMixer = AnimationMixerPlayable.Create(_graph, 2);

            UpdateBaseClip(_startMotionType);
            UpdateCrouchClip();

            //左右ミキサーを登録(立ち)
            _axisMixer.ConnectInput(0, _horizontalMixer, 0);
            _axisMixer.ConnectInput(1, _verticalMixer, 0);

            _axisMixer.SetInputWeight(0, 0.5f);
            _axisMixer.SetInputWeight(1, 0.5f);

            //左右ミキサーを登録(しゃがみ)
            _crouchAxisMixer.ConnectInput(0, _crouchHorizontalMixer, 0);
            _crouchAxisMixer.ConnectInput(1, _crouchVerticalMixer, 0);

            _crouchAxisMixer.SetInputWeight(0, 0.5f);
            _crouchAxisMixer.SetInputWeight(1, 0.5f);

            //立ち/しゃがみを登録(初期は立ち)
            _stanceMixer.ConnectInput(0, _axisMixer, 0);
            _stanceMixer.ConnectInput(1, _crouchAxisMixer, 0);

            _stanceMixer.SetInputWeight(0, 1f);
            _stanceMixer.SetInputWeight(1, 0f);

            //姿勢ミキサーをレイヤーに登録
            _layerMixer.ConnectInput((int)AnimationLayer.Base, _stanceMixer, 0);
            _layerMixer.SetInputWeight((int)AnimationLayer.Base, 1f);

            //ブレンドミキサー(立ち)
            _axisBlend = new(_baseBlend, 2);
            _horizontalBlend = new(_baseBlend, 3);
            _verticalBlend = new(_baseBlend, 4);

            //ブレンドミキサー(しゃがみ)
            _crouchAxisBlend = new(_baseBlend, 2);
            _crouchHorizontalBlend = new(_baseBlend, 3);
            _crouchVerticalBlend = new(_baseBlend, 4);

            //ブレンドミキサー(立ち/しゃがみ)
            _stanceBlend = new(_baseBlend, 2);

            if (_rigBuilder == null)
                _rigBuilder = GetComponent<RigBuilder>();

            if (_rigBuilder != null && !_rigBuilder.Build(_graph))
                Debug.LogError("[Animation] RigBuilder could not join the animation graph.");

            _graph.Play();
        }

        private void LateUpdate()
        {
            if (_graph.IsValid())
            {
                _rigBuilder?.SyncLayers();
                _graph.Evaluate(GameTimer.DeltaTime);
            }
        }

        private void OnDestroy()
        {
            _graph.Destroy();
            _topLayerToken?.Cancel();
            _topLayerToken?.Dispose();
        }

        public void SetCrouching(bool isCrouching)
        {
            _isCrouching = isCrouching;
        }

        public void SetLocomotionPlaybackSpeed(float moveSpeed, float walkSpeed, float runSpeed)
        {
            _walkPlaybackSpeed = walkSpeed > 0f ? Mathf.Max(0f, moveSpeed / walkSpeed) : 1f;
            _runPlaybackSpeed = runSpeed > 0f ? Mathf.Max(0f, moveSpeed / runSpeed) : 1f;

            SetPlaybackSpeed(_walkForwardPlayable, _walkPlaybackSpeed);
            SetPlaybackSpeed(_walkRightPlayable, _walkPlaybackSpeed);
            SetPlaybackSpeed(_walkLeftPlayable, _walkPlaybackSpeed);
            SetPlaybackSpeed(_walkBackPlayable, _walkPlaybackSpeed);
            SetPlaybackSpeed(_runPlayable, _runPlaybackSpeed);
        }

        public void Tick(Vector2 moveAmount)
        {

            Vector2 clampedMoveAmount;

            clampedMoveAmount.x = Mathf.Clamp(moveAmount.x, -1f, 1f) + 1f;
            clampedMoveAmount.y = Mathf.Clamp(moveAmount.y, -1f, 2f) + 1f;

            //立ち
            _horizontalBlend.Tick(_horizontalMixer,clampedMoveAmount.x);
            _verticalBlend.Tick(_verticalMixer,clampedMoveAmount.y);

            //しゃがみ(Runが無いので前後は最大1)
            _crouchHorizontalBlend.Tick(_crouchHorizontalMixer, clampedMoveAmount.x);
            _crouchVerticalBlend.Tick(_crouchVerticalMixer, clampedMoveAmount.y);

            float horizontal = Mathf.Abs(moveAmount.x);
            float vertical = Mathf.Abs(moveAmount.y);
            float total = horizontal + vertical;

            float target = total > 0f ? vertical / total : 0.5f;

            _axisBlend.Tick(_axisMixer, target);
            _crouchAxisBlend.Tick(_crouchAxisMixer, target);

            //立ち/しゃがみの切り替え
            _stanceBlend.Tick(_stanceMixer, _isCrouching ? 1f : 0f);
        }

        public void UpdateBaseClip(MotionType type)
        {
            _currentGroup = _stateMotionData.GetMotionGroup(type);

            if (_currentGroup == null)
                return;

            var idle = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_currentGroup.IdleClip).Clip);
            var idle2 = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_currentGroup.IdleClip).Clip);
            _walkForwardPlayable = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_currentGroup.WalkForwardClip).Clip);
            _walkRightPlayable = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_currentGroup.WalkRightClip).Clip);
            _walkLeftPlayable = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_currentGroup.WalkLeftClip).Clip);
            _walkBackPlayable = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_currentGroup.WalkBackClip).Clip);
            _runPlayable = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_currentGroup.RunClip).Clip);
            SetPlaybackSpeed(_walkForwardPlayable, _walkPlaybackSpeed);
            SetPlaybackSpeed(_walkRightPlayable, _walkPlaybackSpeed);
            SetPlaybackSpeed(_walkLeftPlayable, _walkPlaybackSpeed);
            SetPlaybackSpeed(_walkBackPlayable, _walkPlaybackSpeed);
            SetPlaybackSpeed(_runPlayable, _runPlaybackSpeed);

            TryDisconnect(_horizontalMixer, 0);
            TryDisconnect(_horizontalMixer, 1);
            TryDisconnect(_horizontalMixer, 2);

            TryDisconnect(_verticalMixer, 0);
            TryDisconnect(_verticalMixer, 1);
            TryDisconnect(_verticalMixer, 2);
            TryDisconnect(_verticalMixer, 3);

            _horizontalMixer.ConnectInput(0, _walkLeftPlayable, 0);
            _horizontalMixer.ConnectInput(1, idle, 0);
            _horizontalMixer.ConnectInput(2, _walkRightPlayable, 0);

            _verticalMixer.ConnectInput(0, _walkBackPlayable, 0);
            _verticalMixer.ConnectInput(1, idle2, 0);
            _verticalMixer.ConnectInput(2, _walkForwardPlayable, 0);
            _verticalMixer.ConnectInput(3, _runPlayable, 0);

        }

        private static void SetPlaybackSpeed(AnimationClipPlayable playable, float speed)
        {
            if (playable.IsValid())
            {
                playable.SetSpeed(speed);
            }
        }

        public IReadOnlyAnimationPlaybackState PlayOneShot(EnumGroupBase groupBase)
        {
            //既に実行中だった場合はキャンセル
            _topLayerToken?.Cancel();
            _topLayerToken?.Dispose();
            _topLayerToken = new CancellationTokenSource();
            var playbackState = new AnimationPlaybackState();
            PlayOneShotAsync(groupBase, playbackState, _topLayerToken.Token).Forget();
            return playbackState;
        }

        public void StopPlayOneShot()
        {
            _currentPlayOneShot?.OnStop();
        }

        public void PlayDie()
        {
            Debug.Log("Die");
            _topLayerToken?.Cancel();
            PlayDieAsync().Forget();
        }

        private void UpdateCrouchClip()
        {
            _crouchGroup = _stateMotionData.GetMotionGroup(_crouchingMotionType);

            if (_crouchGroup == null)
                return;

            var idle = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_crouchGroup.IdleClip).Clip);
            var idle2 = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_crouchGroup.IdleClip).Clip);
            var walkForward = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_crouchGroup.WalkForwardClip).Clip);
            var walkRight = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_crouchGroup.WalkRightClip).Clip);
            var walkLeft = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_crouchGroup.WalkLeftClip).Clip);
            var walkBack = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_crouchGroup.WalkBackClip).Clip);
            var run = AnimationClipPlayable.Create(_graph, _container.GetAnimation(_crouchGroup.RunClip).Clip);

            for (int i = 0; i < _crouchHorizontalMixer.GetInputCount(); i++)
                TryDisconnect(_crouchHorizontalMixer, i);

            for (int i = 0; i < _crouchVerticalMixer.GetInputCount(); i++)
                TryDisconnect(_crouchVerticalMixer, i);

            _crouchHorizontalMixer.ConnectInput(0, walkLeft, 0);
            _crouchHorizontalMixer.ConnectInput(1, idle, 0);
            _crouchHorizontalMixer.ConnectInput(2, walkRight, 0);

            _crouchVerticalMixer.ConnectInput(0, walkBack, 0);
            _crouchVerticalMixer.ConnectInput(1, idle2, 0);
            _crouchVerticalMixer.ConnectInput(2, walkForward, 0);
            _crouchVerticalMixer.ConnectInput(3, run, 0);
        }

        private async UniTask PlayDieAsync()
        {
            var animationData = _container.GetAnimation(_currentGroup.DieClip);

            var playable = AnimationClipPlayable.Create(_graph, animationData.Clip);
            playable.SetSpeed(animationData.Speed);

            TryDisconnect(_layerMixer, (int)AnimationLayer.TopLayer);
            _layerMixer.ConnectInput((int)AnimationLayer.TopLayer, playable, 0);
            _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, 0f);

            // Maskを設定
            var mask = _container.GetMask(animationData.AvatarMaskType);
            _layerMixer.SetLayerMaskFromAvatarMask((int)AnimationLayer.TopLayer, mask);

            float elapsedTime = 0f;
            float blendDuration = animationData.Blend.Duration;

            if (blendDuration <= 0f)
            {
                _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, 1f);
                return;
            }

            while (elapsedTime < blendDuration)
            {
                float progress = Mathf.Clamp01(elapsedTime / blendDuration);

                _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, progress);

                elapsedTime += GameTimer.DeltaTime;
                await UniTask.Yield(destroyCancellationToken);
            }

            // 最後に必ず1にする
            _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, 1f);
        }

        private async UniTask PlayOneShotAsync(EnumGroupBase groupBase, AnimationPlaybackState playbackState, CancellationToken token)
        {
            var animationData = _container.GetAnimation(groupBase);
            var playable = AnimationClipPlayable.Create(_graph, animationData.Clip);
            _currentPlayOneShot = playbackState;

            //単発クリップを専用レイヤーにセット
            TryDisconnect(_layerMixer, (int)AnimationLayer.TopLayer);
            _layerMixer.ConnectInput((int)AnimationLayer.TopLayer, playable, 0);
            _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, 0f);

            //Maskを設定
            var mask = _container.GetMask(animationData.AvatarMaskType);
            _layerMixer.SetLayerMaskFromAvatarMask((int)AnimationLayer.TopLayer, mask);

            float elapsedTime = 0f;
            float clipLength = animationData.Clip.length;
            float blendDuration = animationData.Blend.Duration;

            playbackState.StopAnimation += () =>
            {
                elapsedTime = clipLength - blendDuration;
            };

            try
            {
                //Animation中待機処理
                while (elapsedTime < clipLength)
                {
                    // 開始Blend
                    if (elapsedTime < blendDuration)
                    {
                        float normalizedTime = elapsedTime / blendDuration;
                        float curveValue = animationData.Blend.Curve.Evaluate(normalizedTime);

                        _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, curveValue);
                    }
                    // 終了Blend
                    else if (elapsedTime >= clipLength - blendDuration)
                    {
                        float normalizedTime = (elapsedTime - (clipLength - blendDuration)) / blendDuration;
                        float curveValue = animationData.Blend.Curve.Evaluate(normalizedTime);

                        _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, 1f - curveValue);
                    }
                    // Blendなし
                    else
                    {
                        _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, 1f);
                    }

                    await UniTask.Yield(cancellationToken: token);
                    elapsedTime += GameTimer.DeltaTime;
                    playbackState.Time = elapsedTime;
                }
            }
            catch (OperationCanceledException)
            {
                // 新しい再生が TopLayer を使っているので触らない
                playbackState.IsPlaying = false;
                return;
            }

            // 自分がまだ最新のときだけ片付ける
            if (_currentPlayOneShot == playbackState)
            {
                TryDisconnect(_layerMixer, (int)AnimationLayer.TopLayer);
                _layerMixer.SetInputWeight((int)AnimationLayer.TopLayer, 0f);
            }
            playbackState.IsPlaying = false;
        }

        private void TryDisconnect(Playable playable, int inputPot)
        {
            var input = playable.GetInput(inputPot);
            if (!input.IsValid()) return;

            playable.DisconnectInput(inputPot);
            input.Destroy();
        }
    }

    /// <summary>
    /// AnimationMixerPlayableの各入力ウェイトを、BlendDataのカーブに沿って滑らかに遷移させるクラス。
    /// </summary>
    [Serializable]
    public class BlendMixer
    {
        private BlendData _blendData;

        private float _blendPosition;
        private float _blendStart;
        private float _blendTarget;
        private float _blendTime;

        private int _inputCount;

        public BlendMixer(BlendData blendData, int inputCount)
        {
            _blendData = blendData;
            _inputCount = inputCount;
        }

        public void Tick(AnimationMixerPlayable axisMixer, float target)
        {
            if (!Mathf.Approximately(target, _blendTarget))
            {
                _blendStart = _blendPosition;
                _blendTarget = target;
                _blendTime = 0f;
            }

            if (!Mathf.Approximately(_blendStart, _blendTarget))
            {
                _blendTime += GameTimer.DeltaTime;

                var t = Mathf.Clamp01(_blendTime / _blendData.Duration);
                t = _blendData.Curve.Evaluate(t);

                _blendPosition = Mathf.Lerp(
                    _blendStart,
                    _blendTarget,
                    t
                );
            }

            SetBlendWeight(axisMixer, _blendPosition);
        }

        private void SetBlendWeight(AnimationMixerPlayable baseMixer, float blendPosition)
        {
            for (int i = 0; i < _inputCount; i++)
            {
                float weight = Mathf.Clamp01(1f - Mathf.Abs(blendPosition - i));
                baseMixer.SetInputWeight(i, weight);
            }
        }
    }
}