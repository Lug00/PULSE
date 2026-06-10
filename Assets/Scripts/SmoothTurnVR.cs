using UnityEngine;
using UnityEngine.InputSystem;
using Unity.XR.CoreUtils;

public class SmoothTurnVR : MonoBehaviour
{
    public XROrigin xrOrigin;

    public InputActionReference turnAction;

    public float turnSpeed = 90f;

    void Update()
    {
        Vector2 input = turnAction.action.ReadValue<Vector2>();

        xrOrigin.transform.Rotate(
            Vector3.up,
            input.x * turnSpeed * Time.deltaTime,
            Space.World);
    }
}