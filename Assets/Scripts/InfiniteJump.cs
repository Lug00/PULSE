using UnityEngine;
using UnityEngine.InputSystem;

public class InfiniteJump : MonoBehaviour
{
    public CharacterController controller;

    public InputActionReference jumpAction;

    public float jumpForce = 3f;

    private Vector3 velocity;

    void Update()
    {
        if (jumpAction.action.WasPressedThisFrame())
        {
            velocity.y = jumpForce;
        }

        velocity += Physics.gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}