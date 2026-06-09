using UnityEngine;

public class TeleportAbility : MonoBehaviour
{
    public float distance = 10f;

    public void Use()
    {
        transform.position += transform.forward * distance;
    }
}
