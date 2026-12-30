using UnityEngine;
using UnityEngine.InputSystem;

public class InfiniteJump : MonoBehaviour
{
    public CharacterController controller;
    public InputActionReference jumpAction;

    public float jumpForce = 3f;
    public float gravityScale = 0.5f;
    public float maxSpeed = 12f;
    public float airDrag = 0.1f;

    private Vector3 velocity;
    public Vector3 Velocity => velocity;

    void OnEnable() => jumpAction.action.Enable();
    void OnDisable() => jumpAction.action.Disable();


    void Update()
    {
        if (jumpAction.action.WasPressedThisFrame())
            velocity.y = jumpForce;

        velocity += Physics.gravity * gravityScale * Time.deltaTime;

        // Arrastre suave en el aire, conserva el momentum del anclaje
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
        float drag = controller.isGrounded ? 8f : airDrag;
        horizontal = Vector3.Lerp(horizontal, Vector3.zero,
            1f - Mathf.Exp(-drag * Time.deltaTime));
        velocity.x = horizontal.x;
        velocity.z = horizontal.z;

        if (velocity.magnitude > maxSpeed)
            velocity = velocity.normalized * maxSpeed;

        controller.Move(velocity * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -1f;
    }

    public void AddVelocity(Vector3 amount)
    {
        velocity += amount;
    }
}