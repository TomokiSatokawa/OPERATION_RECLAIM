using UnityEngine;

public class BotAiming : MonoBehaviour
{
    private InGame.Player.Rifle.RifleRotation _rifleRotation;

    private void Awake()
    {
        _rifleRotation = GetComponent<InGame.Player.Rifle.RifleRotation>();
    }

    public void UpdateTarget(Vector3 pos, Vector3 shotOrigin)
    {
        Vector3 direction = pos - shotOrigin;
        float horizontalDistance = new Vector2(direction.x, direction.z).magnitude;
        if (direction.sqrMagnitude <= Mathf.Epsilon || _rifleRotation == null)
            return;

        // Player aim drives RifleRotation from a vertical angle. Use the same
        // path so its authored pivot offsets and model axes stay intact.
        float verticalAngle = -Mathf.Atan2(direction.y, horizontalDistance) * Mathf.Rad2Deg;
        _rifleRotation.SetAimAngle(verticalAngle);
    }
}
