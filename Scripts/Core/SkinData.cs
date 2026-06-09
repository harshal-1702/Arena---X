using UnityEngine;

[CreateAssetMenu(menuName = "Game/Skin")]
public class SkinData : ScriptableObject
{
    public string skinName;
    public Color bodyColor;
    public Color glowColor;
}
