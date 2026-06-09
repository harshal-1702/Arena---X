using UnityEngine;

public class LegendaryAbility : MonoBehaviour
{
    public float radius = 8f;
    public int damage = 60;

    public void Use()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider c in hits)
        {
            HealthSystem hs = c.GetComponentInParent<HealthSystem>();
            if (hs && hs.transform.root != transform.root)
            {
                hs.TakeDamage(damage);
                continue;
            }

            Health h = c.GetComponentInParent<Health>();
            if (h && h.transform.root != transform.root)
                h.TakeDamage(damage);
        }
    }
}
