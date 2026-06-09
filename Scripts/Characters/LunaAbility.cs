using UnityEngine;

public class LunaAbility : MonoBehaviour
{
    public float radius = 10f;

    public void Use()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider c in hits)
        {
            HealthSystem hs = c.GetComponentInParent<HealthSystem>();
            if (hs != null)
            {
                hs.Heal(30);
                continue;
            }

            Health h = c.GetComponent<Health>();

            if (h != null)
                h.Heal(30);
        }
    }
}
