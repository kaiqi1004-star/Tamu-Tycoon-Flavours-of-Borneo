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

    [Header("Result Buttons")]
    public Button nextDayButton;
    public Button retryDayButton;

    [Header("Game Completion")]
    public GameObject gameCompletionPanel;
    public TMP_Text nextDayButtonText;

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

        finance.EndDay();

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
    }

    public void CloseReport()
    {
        if (dayFailed)
            return;

        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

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

            return;
        }

        // Advance to the next business day.
        finance.currentDay++;
        currentDay = finance.currentDay;

        finance.StartNewDay();
        finance.SaveDayStart();

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.SaveDayStart();
        }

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

        currentDay = finance.currentDay;
        dayFailed = false;

        if (reportPanel != null)
            reportPanel.SetActive(false);

        Debug.Log("Day " + currentDay + " restarted!");
    }
}