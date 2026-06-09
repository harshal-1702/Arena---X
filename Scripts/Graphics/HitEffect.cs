using UnityEngine;

public class HitEffect : MonoBehaviour
{
    public ParticleSystem hitParticles;

    public void PlayEffect(Vector3 pos)
    {
        Instantiate(hitParticles, pos, Quaternion.identity);
    }
}
