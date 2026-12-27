
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class DailyReportUI : MonoBehaviour
{
    [Header("Report UI")]
    public GameObject reportPanel;
    public TMP_Text dayText;
    public TMP_Text reportText;
    public TMP_Text resultTitleText;
    public TMP_Text reportBalanceText;

    [Header("Result Buttons")]
    public Button nextDayButton;
    public Button retryDayButton;

    [Header("Game Completion")]
    public GameObject gameCompletionPanel;
    public TMP_Text nextDayButtonText;

    [Header("Day Settings")]
    public int currentDay = 1;
    public DayConfiguration dayConfiguration;

    [Header("Report Backgrounds")]
    public Image reportBackgroundImage;
    public Sprite successBackground;
    public Sprite failedBackground;

    private bool dayFailed = false;
    private bool reportClosed = false;
    private void Start()
    {
        if (FinanceManager.Instance != null)
        {
            currentDay = FinanceManager.Instance.currentDay;
        }

        if (reportPanel != null)
            reportPanel.SetActive(false);

        if (gameCompletionPanel != null)
            gameCompletionPanel.SetActive(false);
    }

    public void ShowReport()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
        {
            Debug.LogWarning("FinanceManager not found!");
            return;
        }

        currentDay = finance.currentDay;

        reportClosed = false;

        finance.EndDay();

      

        // Get daily revenue goal.
        int revenueGoal = 0;

        bool hasRevenueGoal =
            dayConfiguration != null &&
            dayConfiguration.RevenueTargets != null &&
            dayConfiguration.RevenueTargets.Length > 0;

        if (hasRevenueGoal)
        {
            int dayIndex = Mathf.Clamp(
                currentDay - 1,
                0,
                dayConfiguration.RevenueTargets.Length - 1
            );

            revenueGoal =
                dayConfiguration.RevenueTargets[dayIndex];
        }
        else
        {
            Debug.LogWarning("Revenue goals are not assigned!");
        }

        bool targetAchieved =
            hasRevenueGoal &&
            finance.dailyRevenue >= revenueGoal;
        dayFailed =
    finance.balance <= 0f ||
    !targetAchieved;
        // Save the completed business report.
        if (!dayFailed)
        {
            LastBusinessReport.Save(new LastBusinessReport
            {
                day = currentDay,
                revenueGoal = revenueGoal,
                revenue = finance.dailyRevenue,
                tips = finance.dailyTips,
                ingredientCost = finance.ingredientCosts,
                shopRent = finance.dailyRent,
                netProfit = finance.dailyProfit,
                balance = finance.balance,
                targetAchieved = targetAchieved,
                businessFailed = dayFailed
            });
        }

        string targetStatus = !hasRevenueGoal
            ? "N/A"
            : targetAchieved
                ? "<color=#39834D>ACHIEVED</color>"
                : "<color=#B84A3A>NOT ACHIEVED</color>";

        string goalDisplay = hasRevenueGoal
            ? $"RM{revenueGoal:F2}"
            : "N/A";

        // Report background.
        if (reportBackgroundImage != null)
        {
            reportBackgroundImage.sprite =
                dayFailed ? failedBackground : successBackground;
        }

        // Day number.
        if (dayText != null)
        {
            dayText.text = "DAY " + currentDay;
        }

        // Final player balance.
        if (reportBalanceText != null)
        {
            reportBalanceText.text =
                $"RM{finance.balance:F2}";
        }

        // Financial report.
        if (reportText != null)
        {
            reportText.text =
                $"Revenue Goal: <pos=65%>{goalDisplay}\n" +

                $"Revenue: <pos=65%>RM{finance.dailyRevenue:F2}\n" +

                $"Target: <pos=65%>{targetStatus}\n" +

                $"Tips: <pos=65%>RM{finance.dailyTips:F2}\n" +

                $"Ingredient Cost: <pos=65%>RM{finance.ingredientCosts:F2}\n" +

                $"Shop Rent: <pos=65%>RM{finance.dailyRent:F2}\n" +

                "________________________\n" +

                $"<b>Net Profit: <pos=65%>RM{finance.dailyProfit:F2}</b>";
        }

        // Business result.
        if (resultTitleText != null)
        {
            resultTitleText.text = dayFailed
                ? "BUSINESS FAILED"
                : "BUSINESS SUCCESSFUL";

            resultTitleText.color = dayFailed
    ? new Color32(184, 74, 58, 255)
    : new Color32(57, 131, 77, 255);
        }

        // Next day or finish button.
        if (nextDayButtonText != null)
        {
            nextDayButtonText.text =
                currentDay >= 4 ? "FINISH" : "NEXT DAY";
        }

        if (nextDayButton != null)
            nextDayButton.gameObject.SetActive(!dayFailed);

        if (retryDayButton != null)
            retryDayButton.gameObject.SetActive(dayFailed);

        if (reportPanel != null)
            reportPanel.SetActive(true);

        Debug.Log(
            "Day " + currentDay +
            " report generated. Revenue goal: RM" +
            revenueGoal +
            ", Target achieved: " + targetAchieved
        );
    }

    public void CloseReport()
    {
        if (dayFailed || reportClosed)
            return;

        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;
        reportClosed = true;

        // Complete the game after Day 4.
        if (finance.currentDay >= 4)
        {
            Debug.Log("All business days completed!");

            if (gameCompletionPanel == null)
            {
                Debug.LogError(
                    "GameCompletionPanel is not assigned!");
                return;
            }

            if (reportPanel != null)
                reportPanel.SetActive(false);

            gameCompletionPanel.SetActive(true);

            // Clear the save after completing all four days.
            SaveManager.ClearProgress();

            Debug.Log("Game completed! Save cleared.");

            return;
        }

        // Advance to the next business day.
        // Advance to the next business day.
        finance.currentDay = Mathf.Clamp(
            finance.currentDay + 1, 1, 4
        );

        currentDay = finance.currentDay;

        finance.StartNewDay();
        finance.SaveDayStart();

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.SaveDayStart();
        }
        // Automatically save the next business day.
        SaveManager.SaveProgress();

        if (reportPanel != null)
            reportPanel.SetActive(false);

        Debug.Log("Starting Day " + currentDay);

        SceneManager.LoadScene("FoodStallScene");
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenuScene");
    }

    public void RetryDay()
    {
        if (!dayFailed)
            return;

        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        finance.RestoreDayStart();

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.RestoreDayStart();
        }

        Time.timeScale = 1f;

        Debug.Log("Day " + finance.currentDay + " restarted!");

        SceneManager.LoadScene("GameplayScene");
    }
}
