using System;
using UnityEngine;

/// <summary>
/// ‘«‰¹‚Ìİ’è‚ğŠÇ—‚·‚é
/// </summary>
[CreateAssetMenu(fileName = "FootSoundData", menuName = "Scriptable Objects/FootSoundData")]
public class FootSoundData : ScriptableObject
{
    [Serializable]
    public class FootSoundSetting
    {
        [SerializeField] private float _hearingRange;
        [SerializeField, Range(0f, 1f)] private float _volume;

        public float HearingRange => _hearingRange;
        public float Volume => _volume;
    }

    [SerializeField] private FootSoundSetting _walk;
    [SerializeField] private FootSoundSetting _run;
    [SerializeField] private FootSoundSetting _crouchWalk;
    [SerializeField] private FootSoundSetting _crouchRun;

    public FootSoundSetting Walk => _walk;
    public FootSoundSetting Run => _run;
    public FootSoundSetting CrouchWalk => _crouchWalk;
    public FootSoundSetting CrouchRun => _crouchRun;

    public FootSoundSetting GetFootSoundSetting(MovementState state)
    {
        switch (state)
        {
            case MovementState.Idle:
                return null;
            case MovementState.Walk:
                return _walk;
            case MovementState.Run:
                return _run;
            case MovementState.CrouchWalk:
                return _crouchWalk;
            case MovementState.CrouchRun:
                return _crouchRun;
            default:
                return null;
        }
    }
}