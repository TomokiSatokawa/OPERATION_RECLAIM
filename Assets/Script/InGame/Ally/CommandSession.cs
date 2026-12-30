using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 味方に割り当てた指示と目的地を管理するクラス。
/// </summary>
public class CommandSession : IDisposable
{
    private const float TargetPositionSpacing = 1.25f;
    private const float GoldenAngleRadians = 2.39996323f;

    private readonly HashSet<Transform> _allies = new();
    private readonly Dictionary<Transform, Vector3> _targetPositions = new();

    public event Action OnComplete;
    public event Action OnCancel;
    public event Action OnFinish;
    public readonly string Name;
    public Vector3 TargetPosition { get; private set; }

    private bool _isDisposed;

    public CommandSession(Vector3 position, string name)
    {
        TargetPosition = position;
        Name = name;
    }

    public void AddAlly(Transform ally)
    {
        if (_isDisposed)
            return;

        _allies.Add(ally);
    }

    public Vector3 GetTargetPosition(Transform ally)
    {
        if (ally == null)
            return TargetPosition;

        if (_targetPositions.TryGetValue(ally, out Vector3 targetPosition))
            return targetPosition;

        int targetIndex = _targetPositions.Count;
        targetPosition = TargetPosition;
        if (targetIndex > 0)
        {
            float angle = GoldenAngleRadians * (targetIndex - 1);
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * TargetPositionSpacing;
            targetPosition += offset;
        }

        _targetPositions.Add(ally, targetPosition);
        return targetPosition;
    }

    public void RemoveAlly(Transform ally)
    {
        if (_isDisposed)
            return;

        if (!_allies.Remove(ally))
            return;

        _targetPositions.Remove(ally);

        if (_allies.Count == 0)
            Cancel();
    }

    public void Complete()
    {
        if (_isDisposed)
            return;

        OnComplete?.Invoke();
        OnFinish?.Invoke();
        Dispose();
    }

    public void Cancel()
    {
        if (_isDisposed)
            return;

        OnCancel?.Invoke();
        OnFinish?.Invoke();
        Dispose();
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        OnComplete = null;
        OnCancel = null;
    }
}
