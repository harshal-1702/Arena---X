using UnityEngine;

public class IceFloor : MonoBehaviour
{
    void OnCollisionStay(Collision collision)
    {
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.drag = 0.1f;
        }
    }
}
