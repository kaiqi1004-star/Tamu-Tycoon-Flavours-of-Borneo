using UnityEngine;
using TMPro;

public class GameplayFinanceHUD : MonoBehaviour
{
    [Header("Finance HUD")]
    public TMP_Text balanceText;
    public TMP_Text revenueText;

    void Update()
    {
        if (FinanceManager.Instance == null)
            return;

        FinanceManager finance = FinanceManager.Instance;

        if (balanceText != null)
        {
            balanceText.text =
    $"Balance\nRM{finance.balance:0.##}";
        }

        if (revenueText != null)
        {
            revenueText.text =
    $"Revenue\nRM{finance.dailyRevenue:0.##}";
        }
    }
}