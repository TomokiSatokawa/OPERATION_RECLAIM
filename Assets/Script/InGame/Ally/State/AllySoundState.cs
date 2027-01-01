using InGame.Bot.StateMachine;
using UnityEngine;

/// <summary>味方を指定地点に移動させ、発砲音で敵の注意を引く。</summary>
[System.Serializable]
public class AllySoundState : AllyCommandStateBase
{
    [SerializeField] private int _soundCount;

    private bool _hasMoveTarget;
    private int _shotCount = 0;

    public override bool CanTransition(StateContext context)
    {
        return true;
    }

    protected override void OnEnter(StateContext context)
    {
        _hasMoveTarget = StartCommandMove(context, _command.TargetPosition);
        _shotCount = 0;
    }

    protected override void OnExit(StateContext context)
    {

    }

    protected override void OnUpdate(StateContext context)
    {
        if (_hasMoveTarget && !context.BotController.IsMoveBlocked)
        {
            if (!context.BotController.HasArrived || TryContinueCommandMove(context))
                return;

            if (!context.BotController.IsMoveBlocked)
            {
                if (context.BotController.Shot() && ++_shotCount >= _soundCount)
                    _command.RemoveAlly(context.Bot);

                return;
            }
        }

        _command.RemoveAlly(context.Bot);
        RequestChangeState = nameof(AllyIdleState);
    }
}
