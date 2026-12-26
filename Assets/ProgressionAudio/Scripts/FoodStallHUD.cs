using UnityEngine;
using TMPro;

public class FoodStallHUD : MonoBehaviour
{
    public TMP_Text DayText;
    public TMP_Text BalanceText;

    private void Start()
    {
        if (MenuNavigation.ShouldLoadSavedGame)
        {
            if (SaveManager.LoadProgress())
            {
                MenuNavigation.ShouldLoadSavedGame = false;
            }
            else
            {
                Debug.LogWarning("Failed to load saved game!");
                return;
            }
        }
        else
        {
            SaveManager.SaveProgress();
        }

        RefreshHUD();
    }

    public void RefreshHUD()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        if (DayText != null)
        {
            DayText.text = "Day " + finance.currentDay;
        }

        if (BalanceText != null)
        {
            BalanceText.text =
                "RM" + finance.balance.ToString("0.##");
        }
    }
}