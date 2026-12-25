
using UnityEngine;
using TMPro;

public class CakeManager : MonoBehaviour
{
    [Header("Cake UI")]
    public GameObject cakeDisplay;
    public GameObject cakeSlice;
    public TMP_Text cakeStatusText;

    public bool IsCakeReady
    {
        get
        {
            return cakeSlice != null &&
                   cakeSlice.activeSelf;
        }
    }

    private void Start()
    {
        UpdateCakeVisibility();

        if (cakeSlice != null)
            cakeSlice.SetActive(false);
    }

    private bool IsCakeUnlocked()
    {
        FinanceManager finance = FinanceManager.Instance;

        return finance != null &&
               finance.currentDay >= 4 &&
               finance.kekLapisUnlocked;
    }

    public void UpdateCakeVisibility()
    {
        bool unlocked = IsCakeUnlocked();

        if (cakeDisplay != null)
            cakeDisplay.SetActive(unlocked);

        if (cakeStatusText != null)
        {
            cakeStatusText.gameObject.SetActive(unlocked);

            if (unlocked)
                cakeStatusText.text = "Ready to prepare.";
        }

        if (!unlocked && cakeSlice != null)
            cakeSlice.SetActive(false);
    }

    public void PrepareCake()
    {
        if (!IsCakeUnlocked())
            return;

        if (cakeSlice == null || IsCakeReady)
            return;

        cakeSlice.SetActive(true);

        TrashManager trashManager =
            FindAnyObjectByType<TrashManager>();

        if (trashManager != null)
            trashManager.SelectCake();

        if (cakeStatusText != null)
            cakeStatusText.text = "Kek Lapis is ready!";
    }

    public void ServeCake()
    {
        if (!IsCakeReady)
            return;

        cakeSlice.SetActive(false);

        if (cakeStatusText != null)
            cakeStatusText.text = "Ready to prepare.";
    }

    public bool TryServeCake()
    {
        if (!IsCakeUnlocked() || !IsCakeReady)
            return false;

        ServeCake();
        return true;
    }

    public void DiscardCake()
    {
        if (!IsCakeReady)
            return;

        cakeSlice.SetActive(false);

        if (cakeStatusText != null)
            cakeStatusText.text = "Ready to prepare.";

        Debug.Log("Kek Lapis discarded!");
    }
}
