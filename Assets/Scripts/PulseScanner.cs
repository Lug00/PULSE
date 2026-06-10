using UnityEngine;
using UnityEngine.InputSystem;

public class PulseScanner : MonoBehaviour
{
    public InputActionReference scanAction;

    public float scanRadius = 20f;
    public float cooldown = 5f;

    public GameObject scannerWavePrefab;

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
            Debug.Log("TRIGGER DETECTADO");
            Scan();
        }
    }

    public void Scan()
    {
        Debug.Log("SCAN ACTIVADO");

        if (!canScan)
            return;

        Instantiate(
            scannerWavePrefab,
            transform.position,
            Quaternion.identity);

        GameObject wave = Instantiate(
            scannerWavePrefab,
            transform.position,
            Quaternion.identity);

        Collider[] hits =
            Physics.OverlapSphere(transform.position, scanRadius);

        foreach (Collider hit in hits)
        {
            PulseCollectible collectible =
                hit.GetComponent<PulseCollectible>();

            if (collectible != null)
                collectible.Reveal();
        }

        StartCoroutine(ScanCooldown());
    }

    System.Collections.IEnumerator ScanCooldown()
    {
        canScan = false;

        yield return new WaitForSeconds(cooldown);

        canScan = true;
    }
}