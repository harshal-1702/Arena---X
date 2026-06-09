using UnityEngine;

public class CoverObject : MonoBehaviour
{
    public int health = 30000;

    public void TakeDamage(int dmg)
    {
        health -= dmg;

        if (health <= 0)
            Destroy(gameObject);
    }
}
