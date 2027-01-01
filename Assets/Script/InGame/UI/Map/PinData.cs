using UnityEngine;

[System.Serializable]
public class PinData
{
    public Sprite Image;
    public Color Color;
    public float Size = 10f;

    [HideInInspector] public string PinInfo = "";
    [HideInInspector] public bool PlayAppearAnimation;
    [System.NonSerialized] public bool ClampCenterOnly;
    [System.NonSerialized] public float ZoomWeightMultiplier = 1f;

    public PinData CopyWithInfo(string pinInfo)
    {
        var copy = (PinData)MemberwiseClone();
        copy.PinInfo = pinInfo;
        return copy;
    }
}
