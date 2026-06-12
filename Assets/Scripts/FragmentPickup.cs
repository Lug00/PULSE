using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FragmentPickup : MonoBehaviour
{
    XRGrabInteractable grab;

    bool collected;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();

        grab.selectExited.AddListener(OnReleased);

        grab.selectEntered.AddListener(OnCollected);
    }

    void OnReleased(SelectExitEventArgs args)
    {
        PulseGameManager.Instance.CollectFragment();

        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (grab != null)
            grab.selectExited.RemoveListener(OnReleased);
    }

    void OnCollected(SelectEnterEventArgs args)
    {
        if (collected)
            return;

        collected = true;

        PulseGameManager.Instance.CollectFragment();

        Destroy(gameObject, 0.2f);
    }
}