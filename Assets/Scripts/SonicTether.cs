using UnityEngine;
using UnityEngine.InputSystem;

public class SonicTether : MonoBehaviour
{
    [Header("Referencias")]
    public InfiniteJump motor;
    public Transform rightHand;
    public InputActionReference tetherAction;
    public LineRenderer line;

    [Header("Anclaje")]
    public float maxRange = 25f;
    public float pullAcceleration = 18f;
    public float releaseDistance = 1.5f;
    public LayerMask collectibleMask = ~0;

    PulseCollectible anchor;

    void OnEnable() => tetherAction.action.Enable();
    void OnDisable() => tetherAction.action.Disable();

    void Update()
    {
        if (tetherAction.action.WasPressedThisFrame())
            TryAttach();

        if (!tetherAction.action.IsPressed())
            anchor = null;

        if (anchor != null)
        {
            Vector3 toAnchor = anchor.transform.position - motor.transform.position;
            float distance = toAnchor.magnitude;

            if (distance < releaseDistance)
            {
                anchor = null;
            }
            else
            {
                motor.AddVelocity(
                    toAnchor.normalized * pullAcceleration * Time.deltaTime);
            }
        }

        UpdateLine();
    }

    void TryAttach()
    {
        Ray ray = new Ray(rightHand.position, rightHand.forward);

        if (Physics.SphereCast(ray, 0.5f, out RaycastHit hit,
                maxRange, collectibleMask))
        {
            PulseCollectible collectible =
                hit.collider.GetComponentInParent<PulseCollectible>();

            if (collectible != null && collectible.IsRevealed)
                anchor = collectible;
        }
    }

    void UpdateLine()
    {
        if (line == null) return;

        bool active = anchor != null;
        line.enabled = active;
        if (!active) return;

        line.positionCount = 2;
        line.SetPosition(0, rightHand.position);
        line.SetPosition(1, anchor.transform.position);
    }
}