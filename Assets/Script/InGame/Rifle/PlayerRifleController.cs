using System;
using Common;
using CoreKit.DynamicEnum;
using InGame.Bot.Perception;
using PlayerInput;
using R3;
using UnityEngine;

public class PlayerRifleController : MonoBehaviour
{
    [SerializeField] private RifleShooter _shooter;
    [SerializeField] private DynamicEnumValue _shotSe;
    [SerializeField] private float _radius = 50f;

    // Šù‘¶‚Ìw“Çæ‚ð‰ó‚³‚È‚¢‚æ‚¤AShooter‚ÌƒCƒxƒ“ƒg‚Ö’†Œp
    public event Action OnShot
    {
        add => _shooter.OnShot += value;
        remove => _shooter.OnShot -= value;
    }

    private bool _isShot;

    private void Start()
    {
        _shooter.OnShot += HandleShot;

        InputManager.Attack.Subscribe(x =>
        {
            _isShot = x;
            if (x) _shooter.ResetInterval();
        }).RegisterTo(destroyCancellationToken);

        InputManager.Reload.Subscribe(_ => _shooter.Reload())
            .RegisterTo(destroyCancellationToken);
    }

    private void OnDestroy() => _shooter.OnShot -= HandleShot;

    private void Update()
    {
        if (!_isShot) return;

        var result = _shooter.TryShot();
        if (result is ShotResult.NoAmmo or ShotResult.Reloading)
            _isShot = false;
    }

    private void HandleShot()
    {
        SoundManager.SE.PlayOneShot(_shotSe);
        SoundSensor.AddSoundData(transform.position, _radius, TeamType.Player);
    }
}