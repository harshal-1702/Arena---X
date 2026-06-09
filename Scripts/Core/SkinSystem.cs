using UnityEngine;

public class SkinSystem : MonoBehaviour
{
    public Renderer[] parts;

    public void ApplySkin(SkinData skin)
    {
        foreach (var p in parts)
        {
            p.material.color = skin.bodyColor;
            p.material.EnableKeyword("_EMISSION");
            p.material.SetColor("_EmissionColor", skin.glowColor * 5f);
        }
    }
}
