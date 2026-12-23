using UnityEngine;
using TMPro;

public class DailyReportUI : MonoBehaviour
{
    [Header("Report UI")]
    public GameObject reportPanel;
    public TMP_Text dayText;
    public TMP_Text reportText;

    [Header("Day Settings")]
    public int currentDay = 1;

    private void Start()
    {
        if (reportPanel != null)
            reportPanel.SetActive(false);
    }

    public void ShowReport()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        finance.EndDay();

        if (dayText != null)
            dayText.text = "DAY " + currentDay;

        if (reportText != null)
        {
            reportText.text =
                "Revenue: RM" + finance.dailyRevenue.ToString("F2") + "\n\n" +
                "Tips: RM" + finance.dailyTips.ToString("F2") + "\n\n" +
                "Ingredient Cost: RM" + finance.ingredientCosts.ToString("F2") + "\n\n" +
                "Shop Rent: RM" + finance.dailyRent.ToString("F2") + "\n\n" +
                "----------------------------\n\n" +
                "Total Profit: RM" + finance.dailyProfit.ToString("F2");
        }

        if (reportPanel != null)
            reportPanel.SetActive(true);
    }

    public void CloseReport()
    {
        if (reportPanel != null)
            reportPanel.SetActive(false);

        currentDay++;

        FinanceManager finance = FinanceManager.Instance;

        if (finance != null)
            finance.StartNewDay();
    }
}