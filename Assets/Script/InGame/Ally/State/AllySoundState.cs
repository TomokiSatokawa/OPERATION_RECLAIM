using InGame.Ally;
using InGame.Bot.StateMachine;
using UnityEngine;

[System.Serializable]
public class AllySoundState : AllyCommandStateBase
{
    [SerializeField] private int _soundCount;

    private int _shotCount = 0;

    public override bool CanTransition(StateContext context)
    {
        return true;
    }

    protected override void OnEnter(StateContext context)
    {
        context.BotController.SetMoveTarget(_command.TargetPosition, true);
        _shotCount = 0;
    }

    protected override void OnExit(StateContext context)
    {

    }

    protected override void OnUpdate(StateContext context)
    {
        //“ž’…‚µ‚½‚ç‰¹‚ð–Â‚ç‚·
        if (context.BotController.HasArrived)
        {
           if (context.BotController.Shot())
            {
                _shotCount++;

                if( _shotCount >= _soundCount)
                {
                    _command.RemoveAlly(context.Bot);
                }
            }
        }
    }
}
