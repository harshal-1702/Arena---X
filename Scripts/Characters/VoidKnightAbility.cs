using UnityEngine;

public class VoidKnightAbility : MonoBehaviour
{
    public GameObject slashEffect;

    public void Use()
    {
        Instantiate(
            slashEffect,
            transform.position + transform.forward * 2f,
            Quaternion.identity
        );

        Collider[] hits = Physics.OverlapSphere(transform.position, 8f);

        foreach (Collider c in hits)
        {
            HealthSystem hs = c.GetComponentInParent<HealthSystem>();
            if (hs != null)
            {
                hs.TakeDamage(70);
                continue;
            }

            Health h = c.GetComponent<Health>();

            if (h != null)
                h.TakeDamage(70);
        }
    }
}
