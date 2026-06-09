using UnityEngine;

public class RadarIcon : MonoBehaviour
{
    public Transform target;

    void Update()
    {
        if (target != null)
            transform.position = target.position;
    }
}
