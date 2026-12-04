using CoreKit.Sound;
using CoreKit;
using Generated.DynamicEnums;
using InGame.Player.Rifle;
using UnityEngine;

public class BotRifleControl : MonoBehaviour
{
    [SerializeField] private RifleShooter _shooter;
    [SerializeField] private BotAiming _aiming;

    public readonly FlagRegistry IsShot = new();
    public RifleData CurrentRifle => _shooter.CurrentRifle;

    private void Start() => _shooter.OnShot += HandleShot;
    private void OnDestroy() => _shooter.OnShot -= HandleShot;

    public bool ShotUpdate(Vector3 aim,Vector3 target)
    {
        _aiming.UpdateTarget(target, CurrentRifle.ShotPosition.position);
        var result = _shooter.TryShot(aim);
        return result is ShotResult.Fired or ShotResult.Interval;
    }

    public void Reload() => _shooter.Reload();

    private void HandleShot()
        => Sound3DPlayer.Play3D(SEType.Shot, CurrentRifle.ShotPosition.position);
}
