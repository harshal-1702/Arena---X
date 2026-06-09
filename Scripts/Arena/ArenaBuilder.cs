using UnityEngine;

public class ArenaBuilder : MonoBehaviour
{
    public GameObject floor;
    public GameObject wall;
    public GameObject cover;

    public int size = 20;
    public int coverCount = 10;

    void Start()
    {
        BuildArena();
    }

    void BuildArena()
    {
        if (!floor || !wall)
            return;

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                Instantiate(floor, new Vector3(x, 0, z), Quaternion.identity, transform);
            }
        }

        for (int i = 0; i < size; i++)
        {
            Instantiate(wall, new Vector3(i, 1, 0), Quaternion.identity, transform);
            Instantiate(wall, new Vector3(i, 1, size), Quaternion.identity, transform);

            Instantiate(wall, new Vector3(0, 1, i), Quaternion.identity, transform);
            Instantiate(wall, new Vector3(size, 1, i), Quaternion.identity, transform);
        }

        if (!cover)
            return;

        for (int i = 0; i < coverCount; i++)
        {
            int x = Random.Range(2, size - 2);
            int z = Random.Range(2, size - 2);

            Instantiate(cover, new Vector3(x, 0.5f, z), Quaternion.identity, transform);
        }
    }
}
