using UnityEngine;
using UnityEngine.AI;

public class CharacterDisplay : MonoBehaviour
{
    public static CharacterDisplay Instance;

    public Transform spawnPoint;
    public float previewScale = 1.2f;
    public float rotationSpeed = 28f;
    public Vector3 rotationOffset;

    GameObject current;

    void Awake()
    {
        Instance = this;
    }

    public void Show(GameObject prefab)
    {
        if (current != null)
            Destroy(current);

        if (!prefab || !spawnPoint)
            return;

        current = Instantiate(prefab, spawnPoint);
        current.transform.localPosition = Vector3.zero;
        current.transform.localRotation = Quaternion.Euler(rotationOffset);
        current.transform.localScale = Vector3.one * previewScale;

        PreparePreview(current);
    }

    void Update()
    {
        if (current)
            current.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    void PreparePreview(GameObject previewObject)
    {
        foreach (CharacterController controller in previewObject.GetComponentsInChildren<CharacterController>(true))
            controller.enabled = false;

        foreach (NavMeshAgent agent in previewObject.GetComponentsInChildren<NavMeshAgent>(true))
            agent.enabled = false;

        foreach (Collider col in previewObject.GetComponentsInChildren<Collider>(true))
            col.enabled = false;

        foreach (Rigidbody body in previewObject.GetComponentsInChildren<Rigidbody>(true))
        {
            body.isKinematic = true;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        foreach (PlayerController controller in previewObject.GetComponentsInChildren<PlayerController>(true))
            controller.enabled = false;

        foreach (PlayerInput input in previewObject.GetComponentsInChildren<PlayerInput>(true))
            input.enabled = false;

        foreach (Gun gun in previewObject.GetComponentsInChildren<Gun>(true))
            gun.enabled = false;

        foreach (LegendaryGun gun in previewObject.GetComponentsInChildren<LegendaryGun>(true))
            gun.enabled = false;

        foreach (EnemyAI enemy in previewObject.GetComponentsInChildren<EnemyAI>(true))
            enemy.enabled = false;
    }
}
