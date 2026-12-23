using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DailyReportUI : MonoBehaviour
{
    [Header("Report UI")]
    public GameObject reportPanel;
    public TMP_Text dayText;
    public TMP_Text reportText;
    public TMP_Text resultTitleText;

    [Header("Result Buttons")]
    public Button nextDayButton;
    public Button retryDayButton;

    [Header("Day Settings")]
    public int currentDay = 1;

    private bool dayFailed = false;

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

        // Calculate the financial results.
        finance.EndDay();

        // Business fails only when the remaining balance
        // reaches RM0 or becomes negative.
        dayFailed = finance.balance <= 0f;

        // Display day number.
        if (dayText != null)
        {
            dayText.text = "DAY " + currentDay;
        }

        // Display financial report.
        if (reportText != null)
        {
            reportText.text =
                "Revenue: RM" +
                finance.dailyRevenue.ToString("F2") + "\n\n" +

                "Tips: RM" +
                finance.dailyTips.ToString("F2") + "\n\n" +

                "Ingredient Cost: RM" +
                finance.ingredientCosts.ToString("F2") + "\n\n" +

                "Shop Rent: RM" +
                finance.dailyRent.ToString("F2") + "\n\n" +

                "----------------------------\n\n" +

                "Total Profit: RM" +
                finance.dailyProfit.ToString("F2");
        }

        // Display SUCCESS or FAILED.
        if (resultTitleText != null)
        {
            if (dayFailed)
            {
                resultTitleText.text = "BUSINESS FAILED";
                resultTitleText.color =
                    new Color32(184, 74, 58, 255);
            }
            else
            {
                resultTitleText.text = "BUSINESS SUCCESSFUL";
                resultTitleText.color =
                    new Color32(57, 118, 74, 255);
            }
        }

        // Show the appropriate button.
        if (nextDayButton != null)
            nextDayButton.gameObject.SetActive(!dayFailed);

        if (retryDayButton != null)
            retryDayButton.gameObject.SetActive(dayFailed);

        if (reportPanel != null)
            reportPanel.SetActive(true);
    }

    public void CloseReport()
    {
        // Only successful days can advance.
        if (dayFailed)
            return;

        if (reportPanel != null)
            reportPanel.SetActive(false);

        currentDay++;

        FinanceManager finance = FinanceManager.Instance;

        if(finance != null)
{
            finance.StartNewDay();
            finance.SaveDayStart();

            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.SaveDayStart();
            }
        }
    }

    public void RetryDay()
    {
        if (!dayFailed)
            return;

        FinanceManager finance = FinanceManager.Instance;

        if (finance != null)
            finance.RestoreDayStart();

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.RestoreDayStart();

        dayFailed = false;

        if (reportPanel != null)
            reportPanel.SetActive(false);

        Debug.Log("Day restarted successfully!");
    }
}