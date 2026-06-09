using UnityEngine;

public class HealAbility : MonoBehaviour
{
    public int heal = 25;

    public void Use(Health h)
    {
        if (!h)
            return;

        h.Heal(heal);
    }
}
