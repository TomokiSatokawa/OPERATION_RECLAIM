using InGame.Bot.StateMachine;
using UnityEngine;

[System.Serializable]
public class AllyFollowState : BotStateBase
{
    [SerializeField] private float _followDistance;
    [SerializeField] private Transform _player;

    public override bool CanTransition(StateContext context)
    {
        return true;
    }

    protected override void OnEnter(StateContext context)
    {
        context.BotController.StopMove();

        if (_player == null && PlayerManager.Instance != null)
        {
            _player = PlayerManager.Instance.transform;
        }

        if (_player == null)
        {
            Debug.LogError("[AllyFollow] Follow target is not assigned.", context.Bot);
        }
    }

    protected override void OnExit(StateContext context)
    {

    }

    protected override void OnUpdate(StateContext context)
    {
        if (_player == null)
        {
            return;
        }

        //追従開始距離なったらプレイヤーに向かう
        if ((context.Bot.position - _player.position).sqrMagnitude >= _followDistance * _followDistance)
        {
            context.BotController.SetMoveTarget(_player.position,true);
        }
    }
}