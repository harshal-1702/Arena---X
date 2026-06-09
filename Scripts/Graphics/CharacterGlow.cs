using UnityEngine;

public class CharacterGlow : MonoBehaviour
{
    public Material glowMat;

    void Start()
    {
        Renderer[] rends = GetComponentsInChildren<Renderer>();

        foreach (Renderer r in rends)
        {
            r.material = glowMat;
        }
    }
}
