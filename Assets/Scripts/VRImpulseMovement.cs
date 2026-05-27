using UnityEngine;
using UnityEngine.XR;

public class VRImpulseMovement : MonoBehaviour
{
    [Header("References")]
    public Rigidbody playerRb;

    public HandVelTracker leftHand;
    public HandVelTracker rightHand;

    [Header("Movement")]
    public float impulseMultiplier = 1.5f;
    public float maxImpulseForce = 10f;

    [Header("Cooldown")]
    public float impulseCooldown = 0.15f;

    private float cooldownTimer;

    private InputDevice leftDevice;
    private InputDevice rightDevice;

    void Start()
    {
        leftDevice = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;

        bool leftTrigger;
        bool rightTrigger;

        leftDevice.TryGetFeatureValue(CommonUsages.triggerButton, out leftTrigger);
        rightDevice.TryGetFeatureValue(CommonUsages.triggerButton, out rightTrigger);

        if (cooldownTimer <= 0f)
        {
            if (leftTrigger)
            {
                ApplyImpulse(leftHand.Velocity);
            }

            if (rightTrigger)
            {
                ApplyImpulse(rightHand.Velocity);
            }
        }
    }

    void ApplyImpulse(Vector3 handVelocity)
    {
        Vector3 impulseDirection = -handVelocity.normalized;

        float force = handVelocity.magnitude * impulseMultiplier;

        force = Mathf.Clamp(force, 0f, maxImpulseForce);

        playerRb.AddForce(impulseDirection * force, ForceMode.Impulse);

        cooldownTimer = impulseCooldown;
    }
}
