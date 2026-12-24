
using UnityEngine;
using TMPro;

public class CakeManager : MonoBehaviour
{
    public GameObject cakeSlice;

    public TMP_Text cakeStatusText;

    public bool IsCakeReady
    {
        get { return cakeSlice.activeSelf; }
    }

    public void PrepareCake()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null || !finance.kekLapisUnlocked)
        {
            cakeStatusText.text = "Kek Lapis is locked!";
            return;
        }

        FindAnyObjectByType<TrashManager>().SelectCake();

        if (cakeSlice.activeSelf)
            return;

        cakeSlice.SetActive(true);
    }

    public void ServeCake()
    {
        if (!cakeSlice.activeSelf)
            return;

        cakeSlice.SetActive(false);
    }

    public bool TryServeCake()
    {
        if (!IsCakeReady)
            return false;

        ServeCake();
        return true;
    }

    public void DiscardCake()
    {
        if (!cakeSlice.activeSelf)
            return;

        cakeSlice.SetActive(false);
        Debug.Log("Kek Lapis discarded!");
    }
}
