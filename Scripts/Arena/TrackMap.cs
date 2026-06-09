using UnityEngine;

public class TrackMap : MonoBehaviour
{
    public GameObject trackPiece;
    public int segments = 30;
    public float radius = 20f;

    void Start()
    {
        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2 / segments;

            Vector3 pos = new Vector3(
                Mathf.Cos(angle) * radius,
                0,
                Mathf.Sin(angle) * radius
            );

            Instantiate(trackPiece, pos, Quaternion.LookRotation(pos), transform);
        }
    }
}
