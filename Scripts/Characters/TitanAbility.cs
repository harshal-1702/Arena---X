using System.Collections;
using UnityEngine;

public class TitanAbility : MonoBehaviour
{
    public Health hp;
    public HealthSystem healthSystem;

    public void Use()
    {
        StartCoroutine(ShieldMode());
    }

    IEnumerator ShieldMode()
    {
        if (hp)
            hp.SetMaxHealth(hp.maxHealth + 100, false);
        if (healthSystem)
            healthSystem.SetMaxHealth(healthSystem.maxHealth + 100, false);

        yield return new WaitForSeconds(5f);

        if (hp)
            hp.SetMaxHealth(hp.maxHealth - 100, false);
        if (healthSystem)
            healthSystem.SetMaxHealth(healthSystem.maxHealth - 100, false);
    }
}
