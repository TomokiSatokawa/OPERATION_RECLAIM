using Common.Motion;
using InGame.Common;
using InGame.Enemy;
using UnityEngine;

namespace InGame.Bot.StateMachine
{
    /// <summary>
    /// 敵Stateの基底クラス。外部からの呼び出し口(Enter/Update/Exit等)を公開し、
    /// 具体的な処理は継承先がOnXxxをオーバーライドして実装する
    /// </summary>
    [System.Serializable]
    public abstract class BotStateBase : State<StateContext>
    {
        [SerializeField] private float _stopDistance = 3f;
        [SerializeField] private float _waitSecond = 0f;

        private float _waitTime;
        public override void Enter(StateContext context)
        {
            RequestChangeState = null;
            _waitTime = _waitSecond;
            context.BotController.SetStopDistance(_stopDistance);
            OnEnter(context);
        }

        public override void Update(StateContext context)
        {
            _waitTime = Mathf.Max(0f, _waitTime - GameTimer.DeltaTime);
            if (_waitTime > 0f) return;

            OnUpdate(context);
        }

        public override void Exit(StateContext context)
        {
            OnExit(context);
        }

        public abstract bool CanTransition(StateContext context);
        protected abstract void OnEnter(StateContext context);
        protected abstract void OnUpdate(StateContext context);
        protected abstract void OnExit(StateContext context);
    }

    /// <summary>
    /// Stateの処理に必要な参照をまとめたコンテキスト
    /// </summary>
    public struct StateContext
    {
        public TeamType TargetTeam;
        public Transform Player;
        public Transform Bot;
        public AnimationPlayer AnimationPlayer;
        public BotRifleControl RifleControl;
        public BotIcon Icon;

        public BotController BotController;
    }
}
