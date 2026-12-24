
using UnityEngine;
using TMPro;

public class DailyObjectiveManager : MonoBehaviour
{
    public DayManager DayManager;
    public DayConfiguration DayConfiguration;

    public TMP_Text ProfitTargetText;

    public int ProfitTarget;
    public float DailyProfit;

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
            DayConfiguration.ProfitTargets.Length - 1
        );

        ProfitTarget =
            DayConfiguration.ProfitTargets[dayIndex];

        DailyProfit = 0;
        IsTargetAchieved = false;

        UpdateObjectiveText();
    }

    public bool EvaluateDailyResult(float ActualProfit)
    {
        DailyProfit = ActualProfit;

        IsTargetAchieved =
            DailyProfit >= ProfitTarget;

        if (IsTargetAchieved)
        {
            Debug.Log("Daily Target Achieved!");
        }
        else
        {
            Debug.Log("Daily Target Not Achieved!");
        }

        return IsTargetAchieved;
    }

    public void TestDailyResult()
    {
        EvaluateDailyResult(DailyProfit);
    }

    private void UpdateObjectiveText()
    {
        if (ProfitTargetText != null)
        {
            ProfitTargetText.text =
                "Target: RM" + ProfitTarget;
        }
    }
}
