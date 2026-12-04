using UnityEngine;

public  class AimRandomizer : MonoBehaviour
{
    [SerializeField] private float _randomAmount;

    public Vector3 RandomAim(Vector3 pos)
    {
        var randomV3 = new Vector3(GetRandom(), GetRandom(), GetRandom());

        return randomV3 + pos;
    }

    private float GetRandom()
    {
        return Random.Range(-_randomAmount, _randomAmount);
    }
}
