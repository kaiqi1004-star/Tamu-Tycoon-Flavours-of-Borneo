using UnityEngine;
using System.Collections.Generic;

public class FoodMenuManager : MonoBehaviour
{
    [Header("Current Day")]
    public int currentDay = 1;

    [Header("Available Food")]
    public List<string> availableFoods = new List<string>();

    void Start()
    {
        UpdateDailyMenu();
    }

    public void UpdateDailyMenu()
    {
        availableFoods.Clear();

        if (currentDay >= 1)
            availableFoods.Add("Laksa Sarawak");

        FinanceManager finance = FinanceManager.Instance;

        if (currentDay >= 2 &&
            finance != null &&
            finance.tehCPengUnlocked)
        {
            availableFoods.Add("Teh C Peng Special");
        }

        if (currentDay >= 4 &&
            finance != null &&
            finance.kekLapisUnlocked)
        {
            availableFoods.Add("Kek Lapis");
        }

        Debug.Log("Day " + currentDay + " Menu Updated");

        foreach (string food in availableFoods)
        {
            Debug.Log("Available Food: " + food);
        }
    }

    public void SetDay(int day)
    {
        currentDay = Mathf.Clamp(day, 1, 4);
        UpdateDailyMenu();
    }

    public bool IsFoodAvailable(string foodName)
    {
        return availableFoods.Contains(foodName);
    }
}
