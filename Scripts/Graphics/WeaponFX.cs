using UnityEngine;

public class WeaponFX : MonoBehaviour
{
    public ParticleSystem muzzleFlash;

    public AudioSource gunSound;

    public void PlayFX()
    {
        if (muzzleFlash)
            muzzleFlash.Play();

        if (gunSound)
            gunSound.Play();
    }
}
