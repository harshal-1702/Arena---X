using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 5, -8);
    public float smooth = 8f;
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;
    public float maxPitch = 45f;
    public bool rotateTarget = true;

    BattleManager battleManager;
    float yaw;
    float pitch = 15f;

    void Start()
    {
        if (!target)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player)
                target = player.transform;
        }

        if (target)
            yaw = target.eulerAngles.y;

        battleManager = FindObjectOfType<BattleManager>();
    }

    void LateUpdate()
    {
        if (!target)
            return;

        if (!battleManager || battleManager.BattleStarted)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (rotateTarget)
            target.rotation = Quaternion.Euler(0f, yaw, 0f);

        Vector3 desired = target.position + rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, smooth * Time.deltaTime);
    }
}
