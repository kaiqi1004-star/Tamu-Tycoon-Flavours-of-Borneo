using UnityEngine;
using TMPro;

public class BusinessTimer : MonoBehaviour
{
    public DayManager DayManager;
    public TMP_Text TimerText;

    [Header("Cooking Tutorial")]
    public CookingTutorialManager CookingTutorialManager;

    public float RemainingTime;
    public bool IsBusinessOpen = false;

    public int[] DayDurations = { 120, 150, 150, 180 };

    private void Start()
    {
        DayManager.SyncDayFromFinance();
        PrepareTimer();
    }

    private void Update()
    {
        if (!IsBusinessOpen)
            return;

        // Pause the business timer during cooking tutorial.
        if (CookingTutorialManager != null &&
            CookingTutorialManager.IsCookingTutorialActive)
        {
            return;
        }

        RemainingTime -= Time.deltaTime;

        if (RemainingTime <= 0)
        {
            RemainingTime = 0;
            EndBusiness();
        }

        UpdateTimerText();
    }

    public void PrepareTimer()
    {
        IsBusinessOpen = false;

        int dayIndex = Mathf.Clamp(
            DayManager.CurrentDay - 1,
            0,
            DayDurations.Length - 1
        );

        RemainingTime = DayDurations[dayIndex];

        UpdateTimerText();
    }

    public void StartBusiness()
    {
        if (IsBusinessOpen || RemainingTime <= 0)
            return;

        IsBusinessOpen = true;

        Debug.Log("Business started!");
    }

    public void EndBusiness()
    {
        IsBusinessOpen = false;

        Debug.Log("Business ended!");
    }

    private void UpdateTimerText()
    {
        int totalSeconds = Mathf.CeilToInt(RemainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        if (TimerText != null)
        {
            TimerText.text =
                $"Time\n{minutes:00}:{seconds:00}";
        }
    }
}