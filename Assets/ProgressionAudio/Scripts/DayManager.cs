using UnityEngine;
using TMPro;

public class DayManager : MonoBehaviour
{
    public int CurrentDay = 1;
    public int MaxDay = 4;

    public TMP_Text DayText;

    private void Awake()
    {
        SyncDayFromFinance();
    }

    private void Start()
    {
        SyncDayFromFinance();
    }

    public void SyncDayFromFinance()
    {
        if (FinanceManager.Instance != null)
        {
            CurrentDay = Mathf.Clamp(
                FinanceManager.Instance.currentDay,
                1,
                MaxDay
            );
        }

        UpdateDayText();
    }

    public void NextDay()
    {
        if (CurrentDay < MaxDay)
        {
            CurrentDay++;
            UpdateDayText();

            Debug.Log("Day " + CurrentDay + " started!");
        }
        else
        {
            Debug.Log("All business days completed!");
        }
    }

    public void ResetDay()
    {
        CurrentDay = 1;
        UpdateDayText();
    }

    private void UpdateDayText()
    {
        if (DayText != null)
        {
            DayText.text = "Day\n" + CurrentDay;
        }
    }
}