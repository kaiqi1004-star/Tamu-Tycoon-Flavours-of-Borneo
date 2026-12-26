using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FoodStallReportUI : MonoBehaviour
{
    [Header("Report UI")]
    public GameObject reportPanel;
    public TMP_Text dayText;
    public TMP_Text reportText;
    public TMP_Text resultTitleText;
    public TMP_Text reportBalanceText;

    [Header("Report Buttons")]
    public Button closeButton;
    public Button retryButton;
    public TMP_Text closeButtonText;

    [Header("Report Background")]
    public Image reportBackgroundImage;
    public Sprite successBackground;

    private void Start()
    {
        reportPanel.SetActive(false);
    }

    public void ShowLastReport()
    {
        LastBusinessReport report =
            LastBusinessReport.Load();

        closeButton.gameObject.SetActive(true);
        retryButton.gameObject.SetActive(false);

        closeButtonText.text = "CLOSE";

        if (reportBackgroundImage != null &&
            successBackground != null)
        {
            reportBackgroundImage.sprite =
                successBackground;
        }

        // No previous business report.
        if (report == null)
        {
            resultTitleText.text = "BUSINESS REPORT";
            resultTitleText.color =
    new Color32(57, 131, 77, 255);

            dayText.text = "";

            reportBalanceText.text = "";

            reportText.text =
                "No business report available yet.\n\n" +
                "Complete your first business day " +
                "to view your report.";

            reportPanel.SetActive(true);
            return;
        }

        // Display the previous business report.
        resultTitleText.text = "BUSINESS SUCCESSFUL";
        resultTitleText.color = new Color32(57, 131, 77, 255);

        dayText.text = "DAY " + report.day;

        reportBalanceText.text =
            $"RM{report.balance:F2}";

        string targetStatus = report.targetAchieved
            ? "<color=#39834D>ACHIEVED</color>"
            : "<color=#B84A3A>NOT ACHIEVED</color>";

        reportText.text =
            $"Revenue Goal: <pos=65%>RM{report.revenueGoal:F2}\n" +

            $"Revenue: <pos=65%>RM{report.revenue:F2}\n" +

            $"Target: <pos=65%>{targetStatus}\n" +

            $"Tips: <pos=65%>RM{report.tips:F2}\n" +

            $"Ingredient Cost: <pos=65%>RM{report.ingredientCost:F2}\n" +

            $"Shop Rent: <pos=65%>RM{report.shopRent:F2}\n" +

            "________________________\n" +

            $"<b>Net Profit: <pos=65%>RM{report.netProfit:F2}</b>";

        reportPanel.SetActive(true);

        Debug.Log("Viewing Day " + report.day + " report.");
    }

    public void CloseReport()
    {
        reportPanel.SetActive(false);
    }
}