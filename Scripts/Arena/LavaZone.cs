using UnityEngine;

public class LavaZone : MonoBehaviour
{
    public int damagePerSecond = 2000;

    void OnTriggerStay(Collider other)
    {
        HealthSystem hp = other.GetComponent<HealthSystem>();

        if (hp != null)
        {
            hp.TakeDamage((int)(damagePerSecond * Time.deltaTime));
        }
    }
}
