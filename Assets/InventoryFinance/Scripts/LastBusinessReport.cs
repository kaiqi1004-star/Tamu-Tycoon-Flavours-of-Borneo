using UnityEngine;

[System.Serializable]
public class LastBusinessReport
{
    public int day;
    public int revenueGoal;

    public float revenue;
    public float tips;
    public float ingredientCost;
    public float shopRent;
    public float netProfit;
    public float balance;

    public bool targetAchieved;
    public bool businessFailed;

    private const string SaveKey = "LastBusinessReport";

    public static void Save(LastBusinessReport report)
    {
        string json = JsonUtility.ToJson(report);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();

        Debug.Log("Last Business Report Saved!");
    }

    public static LastBusinessReport Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return null;

        string json = PlayerPrefs.GetString(SaveKey);

        return JsonUtility.FromJson<LastBusinessReport>(json);
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}