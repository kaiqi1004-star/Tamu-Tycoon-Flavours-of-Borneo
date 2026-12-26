
using UnityEngine;
using TMPro;

public class DailyObjectiveManager : MonoBehaviour
{
    public DayManager DayManager;
    public DayConfiguration DayConfiguration;

    public TMP_Text ProfitTargetText;

    public int RevenueTarget;
    public float DailyRevenue;

    public bool IsTargetAchieved = false;

    private void Start()
    {
        DayManager.SyncDayFromFinance();
        PrepareObjective();
    }

    public void PrepareObjective()
    {
        int dayIndex = Mathf.Clamp(
            DayManager.CurrentDay - 1,
            0,
            DayConfiguration.RevenueTargets.Length - 1
        );

        RevenueTarget =
            DayConfiguration.RevenueTargets[dayIndex];

        DailyRevenue = 0;
        IsTargetAchieved = false;

        UpdateObjectiveText();
    }

    public bool EvaluateDailyResult(float ActualRevenue)
    {
        DailyRevenue = ActualRevenue;

        IsTargetAchieved =
            DailyRevenue >= RevenueTarget;

        if (IsTargetAchieved)
        {
            Debug.Log("Daily Revenue Target Achieved!");
        }
        else
        {
            Debug.Log("Daily Revenue Target Not Achieved!");
        }

        return IsTargetAchieved;
    }

    public void TestDailyResult()
    {
        EvaluateDailyResult(DailyRevenue);
    }

    private void UpdateObjectiveText()
    {
        if (ProfitTargetText != null)
        {
            ProfitTargetText.text =
    "Revenue Goal\nRM" + RevenueTarget;
        }
    }
}
