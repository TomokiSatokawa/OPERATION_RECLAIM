using UnityEngine;

public abstract class MovementStateProvider : MonoBehaviour
{
    public abstract MovementState GetState();
}

public enum MovementState
{
    Idle,           // ‘Ò‹@
    Walk,           // •à‚«
    Run,            // ‘–‚è
    CrouchWalk,     // ‚µ‚á‚ª‚Ý•à‚«
    CrouchRun,      // ‚µ‚á‚ª‚Ý‘–‚è
}