
using UnityEngine;

public class UnlockManager : MonoBehaviour
{
    public DayManager DayManager;

    public bool IsLaksaEligible;
    public bool IsTehCPengEligible;
    public bool IsStoveUpgradeEligible;
    public bool IsKekLapisEligible;

    private void Start()
    {
        DayManager.SyncDayFromFinance();
        UpdateUnlockEligibility();
    }

    public void UpdateUnlockEligibility()
    {
        int day = DayManager.CurrentDay;

        IsLaksaEligible = day >= 1;
        IsTehCPengEligible = day >= 2;
        IsStoveUpgradeEligible = day >= 3;
        IsKekLapisEligible = day >= 4;

        Debug.Log("Unlock eligibility updated for Day " + day);
    }

    public bool CanUnlock(string ItemId)
    {
        int day = DayManager.CurrentDay;

        switch (ItemId)
        {
            case "LaksaSarawak":
                return day >= 1;

            case "TehCPengSpecial":
                return day >= 2;

            case "UpgradedStove":
                return day >= 3;

            case "KekLapis":
                return day >= 4;

            default:
                return false;
        }
    }
}
