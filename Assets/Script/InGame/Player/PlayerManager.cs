using System;
using System.Net.NetworkInformation;
using Cysharp.Threading.Tasks;
using InGame;
using InGame.Common;
using InGame.UI.KeyPrompt;
using PlayerInput;
using R3;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : SingletonMonoBehaviour<PlayerManager>
{
    [SerializeField] private TeamUnitRegistry _teamUnitRegistry;
    [SerializeField] private HealthControl _healthControl;
    [SerializeField] private Collider _collider;
    [SerializeField] private Rigidbody _rb;

    private PlayerStatus _currentStatus = PlayerStatus.Normal;
    private bool _isDead;

    private ReactiveProperty<MotionType> _motionType = new(MotionType.Free);
    public ReadOnlyReactiveProperty<MotionType> Type => _motionType;

    private void Start()
    {
        _healthControl.OnDie += OnDie;
    }

    private void Update()
    {
        //Debug
        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
            SetPlayerStatus(PlayerStatus.UIOperation);
            MousePointerControl.Free();
        }

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            SetPlayerStatus(PlayerStatus.Normal);
            MousePointerControl.Locked();
        }
    }

    private void OnDestroy()
    {
        TeamUnitDatabase.Dispose();
    }

    public void SetMotionType(MotionType motionType)
    {
        _motionType.Value = motionType;
    }

    private async void OnDie()
    {
        if (_isDead)
            return;

        _isDead = true;
        _collider.enabled = false;
        _rb.isKinematic = true;
        _teamUnitRegistry.ExitTeam();
        SetPlayerStatus(PlayerStatus.Locked);
        GameManager.Instance.GameOver();

        try
        {
            // A retry destroys this PlayerManager. Cancel the delayed cursor update
            // so it cannot affect the newly loaded game.
            await UniTask.WaitForSeconds(2f, cancellationToken: destroyCancellationToken);
            MousePointerControl.Free();
        }
        catch (OperationCanceledException)
        {
            // The scene was unloaded before the game-over delay completed.
        }
    }
    public void SetPlayerStatus(PlayerStatus status)
    {
        _currentStatus = status;

        bool move = CheckFlag(status, PlayerStatus.Move);
        bool look = CheckFlag(status, PlayerStatus.Look);
        bool action = CheckFlag(status, PlayerStatus.Action);
        bool interact = CheckFlag(status, PlayerStatus.Interact);
        bool ui = CheckFlag(status, PlayerStatus.UI);

        InputManager.SetMoveEnabled(move);
        InputManager.SetLookEnabled(look);
        InputManager.SetActionEnabled(action);
        InputManager.SetInteractEnabled(interact);
        InputManager.SetUIEnabled(ui);

        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Move, move);
        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Crouch, move);
        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Run, move);
        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Look, look);
        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Shot, action);
        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Reload, action);
        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Item, action);
        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Command, action);
        KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Interact, interact);
    }

    private bool CheckFlag(PlayerStatus status, PlayerStatus target)
    {
        return (status & target) == target;
    }
    [Flags]
    public enum PlayerStatus
    {
        /// <summary>すべての操作を制限する</summary>
        Locked = 0,

        // --- 個別の入力 ---
        /// <summary>移動</summary>
        Move = 1 << 0,
        /// <summary>カメラ操作</summary>
        Look = 1 << 1,
        /// <summary>攻撃・スキルなどのアクション</summary>
        Action = 1 << 2,
        /// <summary>インタラクト(拾う・開けるなど)</summary>
        Interact = 1 << 3,
        /// <summary>UI操作(カーソル、決定、キャンセルなど)</summary>
        UI = 1 << 4,

        // --- プリセット ---
        /// <summary>自由に移動・操作できる</summary>
        Normal = Move | Look | Action | Interact,
        /// <summary>移動のみ制限する</summary>
        MovementLocked = Look | Action | Interact,
        /// <summary>カメラのみ制限する</summary>
        CameraLocked = Move | Action | Interact,
        /// <summary>ゲーム操作をすべて制限しUIの操作のみ有効にする</summary>
        UIOperation = UI,
    }
}
