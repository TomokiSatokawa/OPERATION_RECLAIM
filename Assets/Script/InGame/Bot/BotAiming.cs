using UnityEngine;

public class BotAiming : MonoBehaviour
{
    [SerializeField] private Transform _riflePivot;

    public void UpdateTarget(Vector3 pos)
    {
        _riflePivot.rotation = Quaternion.LookRotation(pos);
    }
}
