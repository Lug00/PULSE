using TMPro;
using UnityEngine;
using System.Collections;

public class PulseGameManager : MonoBehaviour
{
    public static PulseGameManager Instance;

    public TMP_Text counterText;

    public GameObject congratsText;

    int totalFragments;
    int collectedFragments;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        PulseCollectible[] fragments =
            FindObjectsByType<PulseCollectible>(
                FindObjectsSortMode.None);

        totalFragments = fragments.Length;

        UpdateUI();

        congratsText.SetActive(false);
    }

    public void CollectFragment()
    {
        collectedFragments++;

        UpdateUI();

        if (collectedFragments >= totalFragments)
        {
            StartCoroutine(ShowCongrats());
        }
    }

    void UpdateUI()
    {
        counterText.text =
            $"Fragments: {collectedFragments} / {totalFragments}";
    }

    IEnumerator ShowCongrats()
    {
        congratsText.SetActive(true);

        yield return new WaitForSeconds(5f);

        congratsText.SetActive(false);
    }
}