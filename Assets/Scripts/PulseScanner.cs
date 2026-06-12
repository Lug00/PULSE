using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PulseScanner : MonoBehaviour
{
    public InputActionReference scanAction;

    public GameObject scannerWavePrefab;

    public float scanRadius = 20f;

    public float cooldown = 3f;

    bool canScan = true;

    void OnEnable()
    {
        scanAction.action.Enable();
    }

    void OnDisable()
    {
        scanAction.action.Disable();
    }

    void Update()
    {
        if (scanAction.action.WasPressedThisFrame())
        {
            Scan();
        }
    }

    void Scan()
    {
        if (!canScan)
            return;

        Instantiate(
            scannerWavePrefab,
            transform.position,
            Quaternion.identity);

        Collider[] hits =
            Physics.OverlapSphere(
                transform.position,
                scanRadius);

        foreach (Collider hit in hits)
        {
            PulseCollectible collectible =
                hit.GetComponentInParent<PulseCollectible>();

            if (collectible != null)
            {
                collectible.Reveal();
            }
        }

        StartCoroutine(ScanCooldown());
    }

    IEnumerator ScanCooldown()
    {
        canScan = false;

        yield return new WaitForSeconds(cooldown);

        canScan = true;
    }
}