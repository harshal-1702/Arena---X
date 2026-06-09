using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    public float gravity = -9.81f;
    public float jumpForce = 2f;

    CharacterController controller;
    BattleManager battleManager;
    Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        battleManager = FindObjectOfType<BattleManager>();
    }

    void Update()
    {
        if (CanMove())
            Move();

        ApplyGravity();
    }

    bool CanMove()
    {
        return !battleManager || battleManager.BattleStarted;
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
