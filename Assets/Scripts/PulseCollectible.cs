using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PulseCollectible : MonoBehaviour
{
    Renderer[] rends;

    XRGrabInteractable grab;

    public AudioClip collectClip;

    bool revealed;
    bool collected;

    public bool IsRevealed => revealed;

    void Awake()
    {
        rends = GetComponentsInChildren<Renderer>();

        grab = GetComponent<XRGrabInteractable>();

        grab.enabled = false;

        foreach (Renderer r in rends)
            r.enabled = false;
    }

    public void Reveal()
    {
        if (revealed)
            return;

        revealed = true;

        grab.enabled = true;

        StartCoroutine(RevealRoutine());
    }

    IEnumerator RevealRoutine()
    {
        foreach (Renderer r in rends)
        {
            r.enabled = true;

            foreach (Material mat in r.materials)
            {
                mat.EnableKeyword("_EMISSION");

                mat.SetColor(
                    "_EmissionColor",
                    Color.cyan * 8f);
            }
        }

        yield return new WaitForSeconds(4f);

        foreach (Renderer r in rends)
        {
            foreach (Material mat in r.materials)
            {
                mat.SetColor(
                    "_EmissionColor",
                    Color.black);
            }
        }
    }

    public void Collected()
    {
        if (collected || !revealed)
            return;

        collected = true;
        PulseGameManager.Instance.CollectFragment();

        if (collectClip != null)
            AudioSource.PlayClipAtPoint(collectClip, transform.position);

        Destroy(gameObject);
    }
}