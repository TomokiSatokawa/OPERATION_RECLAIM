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

    }

    protected override void OnExit(StateContext context)
    {

    }

    protected override void OnUpdate(StateContext context)
    {
        Debug.Log("Follow");
        //追従開始距離なったらプレイヤーに向かう
        if ((context.Bot.position - _player.position).sqrMagnitude >= _followDistance * _followDistance)
        {
            context.BotController.SetMoveTarget(_player.position,true);
        }
    }
}