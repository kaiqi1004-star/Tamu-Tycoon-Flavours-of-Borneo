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

    [Header("Report Backgrounds")]
    public Image reportBackgroundImage;
    public Sprite successBackground;
    public Sprite failedBackground;


    private bool dayFailed = false;

    private void Start()
    {
        if (FinanceManager.Instance != null)
        {
            currentDay = FinanceManager.Instance.currentDay;
        }

        if (reportPanel != null)
            reportPanel.SetActive(false);
    }

    public void ShowReport()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
        {
            Debug.LogWarning("FinanceManager not found!");
            return;
        }

        // Keep the displayed day synchronized.
        currentDay = finance.currentDay;

        // Calculate the financial results.
        finance.EndDay();

        // Business fails only when balance is zero or negative.
        dayFailed = finance.balance <= 0f;

        if (reportBackgroundImage != null)
        {
            reportBackgroundImage.sprite =
                dayFailed ? failedBackground : successBackground;
        }

        if (dayText != null)
        {
            dayText.text = "DAY " + currentDay;
        }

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

        if (nextDayButton != null)
            nextDayButton.gameObject.SetActive(!dayFailed);

        if (retryDayButton != null)
            retryDayButton.gameObject.SetActive(dayFailed);

        if (reportPanel != null)
            reportPanel.SetActive(true);
    }

    public void CloseReport()
    {
        if (dayFailed)
            return;

        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        if (reportPanel != null)
            reportPanel.SetActive(false);

        // Advance to the next day.
        finance.currentDay++;
        currentDay = finance.currentDay;

        // Reset daily financial records.
        finance.StartNewDay();

        // Save the new day's starting financial state.
        finance.SaveDayStart();

        // Save the new day's starting inventory.
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.SaveDayStart();
        }

        Debug.Log("Starting Day " + currentDay);
    }

    public void RetryDay()
    {
        if (!dayFailed)
            return;

        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        // Restore the day's starting financial state.
        finance.RestoreDayStart();

        // Restore ingredient stock.
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.RestoreDayStart();
        }

        currentDay = finance.currentDay;
        dayFailed = false;

        if (reportPanel != null)
            reportPanel.SetActive(false);

        Debug.Log("Day " + currentDay + " restarted!");
    }
}