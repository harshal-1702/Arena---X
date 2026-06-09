using UnityEngine;

public class MiniMapFollow : MonoBehaviour
{
    public Transform target;
    public float height = 20f;

    void LateUpdate()
    {
        if (target == null)
            return;

        transform.position = new Vector3(
            target.position.x,
            target.position.y + height,
            target.position.z
        );
    }
}
