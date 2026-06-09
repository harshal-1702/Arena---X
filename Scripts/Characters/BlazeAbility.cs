using UnityEngine;

public class BlazeAbility : MonoBehaviour
{
    public int fireDamage = 50;

    public void Use()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 7f);

        foreach (Collider c in hits)
        {
            HealthSystem hs = c.GetComponentInParent<HealthSystem>();
            if (hs != null)
            {
                hs.TakeDamage(fireDamage);
                continue;
            }

            Health h = c.GetComponent<Health>();

            if (h != null)
                h.TakeDamage(fireDamage);
        }
    }
}
