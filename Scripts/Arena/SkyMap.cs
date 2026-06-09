using UnityEngine;

public class SkyMap : MonoBehaviour
{
    public GameObject platform;

    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(-15, 15),
                Random.Range(2, 8),
                Random.Range(-15, 15)
            );

            Instantiate(platform, pos, Quaternion.identity, transform);
        }
    }
}
