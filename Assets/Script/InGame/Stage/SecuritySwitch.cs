using System;
using DG.Tweening;
using InGame.Stage;
using UnityEngine;

public class SecuritySwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private SecurityLaser[] _lasers;

    private void SetEnableLaser(bool enable)
    {
        foreach (var laser in _lasers)
        {
            laser.SetLaserEnabled(enable);
        }
    }

    [SerializeField] private Vector3 _targetRotation;
    [SerializeField] private float _duration;
    [SerializeField] private Transform _liver;

    [Header("固いスイッチの演出")]
    [Tooltip("倒す前に逆方向へ引く量（移動量に対する割合）")]
    [SerializeField, Range(0f, 0.3f)] private float _pullBackRatio = 0.08f;
    [Tooltip("逆方向へ引く時間")]
    [SerializeField] private float _pullBackDuration = 0.2f;
    [Tooltip("力をためる間")]
    [SerializeField] private float _holdDuration = 0.08f;
    [Tooltip("倒し切ったときの跳ね返り量（移動量に対する割合）")]
    [SerializeField, Range(0f, 0.2f)] private float _reboundRatio = 0.05f;
    [Tooltip("倒し切ったときの本体の揺れの強さ（0で無効）")]
    [SerializeField] private float _impactShakeStrength = 0.02f;

    [Header("SE（未設定なら鳴らさない）")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _strainClip; // 力を込める音
    [SerializeField] private AudioClip _clunkClip;  // ガコンと入る音

    public event Action OnInteract;

    private bool isOn = true;

    public void Interact()
    {
        if (!isOn)
            return;

        isOn = false;
        PlaySwitchSequence();
    }

    public bool IsValid()
    {
        return isOn;
    }

    private void PlaySwitchSequence()
    {
        Quaternion start = _liver.localRotation;
        Quaternion target = Quaternion.Euler(_targetRotation);

        // 開始→目標を 0〜1 として、その外側/手前の角度を作る
        Quaternion pullBack = Quaternion.SlerpUnclamped(start, target, -_pullBackRatio);
        Quaternion rebound = Quaternion.SlerpUnclamped(start, target, 1f - _reboundRatio);

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);

        // 1. 力を込めて、いったん逆方向にぐっと引く（固くて動き出しに抵抗がある）
        sequence.AppendCallback(() => PlaySe(_strainClip));
        sequence.Append(_liver.DOLocalRotateQuaternion(pullBack, _pullBackDuration).SetEase(Ease.OutQuad));

        // 2. 一瞬ためる
        sequence.AppendInterval(_holdDuration);

        // 3. 重みで加速しながら一気に倒す
        sequence.Append(_liver.DOLocalRotateQuaternion(target, _duration).SetEase(Ease.InCubic));

        // 4. ストッパーに当たった衝撃（ガコン + 本体が揺れる）
        sequence.AppendCallback(PlayImpact);

        // 5. 少し跳ね返ってから、ずしっと収まる
        sequence.Append(_liver.DOLocalRotateQuaternion(rebound, 0.06f).SetEase(Ease.OutQuad));
        sequence.Append(_liver.DOLocalRotateQuaternion(target, 0.08f).SetEase(Ease.InQuad));
        sequence.AppendCallback(() =>
        {
            SetEnableLaser(false);
            OnInteract?.Invoke();
        });
    }

    private void PlayImpact()
    {
        PlaySe(_clunkClip);

        if (_impactShakeStrength > 0f)
            transform.DOShakePosition(0.15f, _impactShakeStrength, 25, 90f, false, true).SetLink(gameObject);
    }

    private void PlaySe(AudioClip clip)
    {
        if (_audioSource != null && clip != null)
            _audioSource.PlayOneShot(clip);
    }
}