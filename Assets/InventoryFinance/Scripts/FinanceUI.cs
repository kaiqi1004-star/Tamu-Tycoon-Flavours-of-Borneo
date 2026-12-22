using UnityEngine;
using TMPro;

public class FinanceUI : MonoBehaviour
{
    public TMP_Text balanceText;
    public TMP_Text dailySummaryText;

    private void Update()
    {
        if (FinanceManager.Instance == null)
            return;

        FinanceManager finance = FinanceManager.Instance;

        // Update the balance.
        if (balanceText != null)
        {
            balanceText.text =
                "BALANCE\nRM" +
                finance.balance.ToString("F2");
        }

        // Update the daily report.
        if (dailySummaryText != null)
        {
            dailySummaryText.text =
                "Revenue:                 RM" + finance.dailyRevenue.ToString("F2") + "\n\n" +
                "Tips:                    RM" + finance.dailyTips.ToString("F2") + "\n\n" +
                "Ingredient Cost:         RM" + finance.ingredientCosts.ToString("F2") + "\n\n" +
                "Shop Rent:               RM" + finance.dailyRent.ToString("F2") + "\n\n" +
                "------------------------------\n\n" +
                "Total Profit:            RM" + finance.dailyProfit.ToString("F2");
        }
    }
}