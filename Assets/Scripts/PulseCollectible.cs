using UnityEngine;
using UnityEngine.InputSystem;


public class PulseCollectible : MonoBehaviour
{
    Renderer[] renderers;

    public Color scanColor = Color.cyan;
    public float revealTime = 5f;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
    }

    public void Reveal()
    {
        StopAllCoroutines();
        StartCoroutine(ScannerEffect());
    }

    System.Collections.IEnumerator ScannerEffect()
    {
        foreach (var r in renderers)
        {
            foreach (var mat in r.materials)
            {
                mat.EnableKeyword("_EMISSION");

                mat.SetColor(
                    "_EmissionColor",
                    scanColor * 5f);
            }
        }

        yield return new WaitForSeconds(revealTime);

        foreach (var r in renderers)
        {
            foreach (var mat in r.materials)
            {
                mat.SetColor(
                    "_EmissionColor",
                    Color.black);
            }
        }
    }
}