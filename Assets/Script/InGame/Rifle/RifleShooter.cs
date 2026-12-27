using System;
using Common;
using Common.Motion;
using CoreKit.ObjectPool;
using InGame.Bot.Perception;
using InGame.Common;
using InGame.Player.Rifle;
using UnityEngine;

public enum ShotResult { Fired, Interval, NoAmmo, Reloading }

/// <summary>Spawns projectiles toward the shared camera aim target and manages firing.</summary>
public class RifleShooter : MonoBehaviour
{
    [SerializeField] private CharacterContext _context;
    [SerializeField] private Transform _mainCamera;
    [SerializeField] private BulletController _bulletPrefab;
    [SerializeField] private RifleEquipper _rifleEquipper;
    [SerializeField] private PoseOverridePlayer _poseOverride;
    [SerializeReference] private EnumGroupBase _reloadAnimation;
    [SerializeReference] private EnumGroupBase _shotAnimation;
    [SerializeField] private PoolManager _poolManager;
    [SerializeField] private PoolObject _shotEffect;
    [SerializeField] private LayerMask _rayMask;
    [SerializeField] private float _rayDistance;
    [SerializeField] private float _bulletDistance;
    [SerializeField, Tooltip("0以下ならRifleDataのShotInterval")]
    private float _intervalOverride;

    [SerializeField] private float _soundHearRadius = 50f;

    public event Action OnShot;
    public RifleData CurrentRifle => _rifleEquipper.CurrentRifle;

    private float _shotCooldownRemaining;

    /// <summary>次の射撃を即座に可能にする(トリガーを引いた瞬間用)</summary>
    public void ResetInterval() => _shotCooldownRemaining = 0f;

    private void Update() => _shotCooldownRemaining = Mathf.Max(0f, _shotCooldownRemaining - GameTimer.DeltaTime);

    private void Start()
    {
        if (_poolManager == null)
            _poolManager = FindAnyObjectByType<PoolManager>();
    }

    public ShotResult TryShot()
    {
        return TryShot(GetAimPosition());
    }

    /// <summary>Fire toward an explicit world-space target, used by bots.</summary>
    public ShotResult TryShot(Vector3 targetPosition)
    {
        if (_shotCooldownRemaining > 0f) return ShotResult.Interval;

        var rifle = CurrentRifle;
        if (rifle.RemainingBulletCount.CurrentValue <= 0) return ShotResult.NoAmmo;
        if (rifle.Reloading.CurrentValue) return ShotResult.Reloading;

        var shotPos = rifle.ShotPosition;
        var bullet = Instantiate(_bulletPrefab, shotPos.position, shotPos.rotation);
        bullet.SetData(targetPosition, _context, _poolManager, transform.root);

        rifle.RemoveBulletCount();
        _poseOverride.PlayOneShot(_shotAnimation);

        var interval = _intervalOverride > 0f ? _intervalOverride : rifle.ShotInterval;
        _shotCooldownRemaining = interval;

        var effect = _poolManager.Get(_shotEffect);
        effect.transform.position = shotPos.position;
        effect.transform.parent = shotPos;
        SoundSensor.AddSoundData(transform.position, _soundHearRadius, _context.TeamType, _context.transform.GetInstanceID());

        OnShot?.Invoke();
        return ShotResult.Fired;
    }

    public void Reload()
    {
        //最大装弾数だったらリロードしない
        if (CurrentRifle.RemainingBulletCount.CurrentValue == CurrentRifle.MaxBulletCount)
            return;

        CurrentRifle.Reload();
        _poseOverride.PlayOneShot(_reloadAnimation);
    }

    /// <summary>Returns the world target shared by muzzle alignment and projectile firing.</summary>
    public Vector3 GetAimPosition()
    {
        var ray = new Ray(_mainCamera.position, _mainCamera.forward);
        Debug.DrawRay(ray.origin, ray.direction * _rayDistance);

        return Physics.Raycast(ray, out var hit, _rayDistance, _rayMask, QueryTriggerInteraction.Ignore)
            ? hit.point
            : ray.origin + ray.direction * _bulletDistance;
    }
}