
using UnityEngine;
using TMPro;

public class DayManager : MonoBehaviour
{
    public int CurrentDay = 1;
    public int MaxDay = 4;

    public TMP_Text DayText;

    private void Start()
    {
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
            DayText.text = "Day " + CurrentDay;
        }
    }
}
