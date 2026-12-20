
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public DayManager DayManager;
    public TutorialManager TutorialManager;
    public CookingTutorialManager CookingTutorialManager;

    public bool HasSavedGame;

    private void Start()
    {
        HasSavedGame =
            PlayerPrefs.GetInt("HasSavedGame", 0) == 1;
    }

    public void SaveGame()
    {
        PlayerPrefs.SetInt("HasSavedGame", 1);

        PlayerPrefs.SetInt(
            "CurrentDay",
            DayManager.CurrentDay
        );

        PlayerPrefs.SetInt(
            "IsTutorialCompleted",
            TutorialManager.IsTutorialCompleted ? 1 : 0
        );

        PlayerPrefs.SetInt(
            "IsCookingTutorialCompleted",
            CookingTutorialManager.IsCookingTutorialCompleted ? 1 : 0
        );

        PlayerPrefs.Save();

        HasSavedGame = true;

        Debug.Log("Game Saved! Day " + DayManager.CurrentDay);
    }

    public void LoadGame()
    {
        if (PlayerPrefs.GetInt("HasSavedGame", 0) == 0)
        {
            Debug.Log("No Saved Game Found!");
            return;
        }

        int savedDay =
            PlayerPrefs.GetInt("CurrentDay", 1);

        DayManager.ResetDay();

        for (int i = 1; i < savedDay; i++)
        {
            DayManager.NextDay();
        }

        TutorialManager.IsTutorialCompleted =
            PlayerPrefs.GetInt("IsTutorialCompleted", 0) == 1;

        CookingTutorialManager.IsCookingTutorialCompleted =
            PlayerPrefs.GetInt("IsCookingTutorialCompleted", 0) == 1;

        HasSavedGame = true;

        Debug.Log("Game Loaded! Day " + DayManager.CurrentDay);
    }

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey("HasSavedGame");
        PlayerPrefs.DeleteKey("CurrentDay");
        PlayerPrefs.DeleteKey("IsTutorialCompleted");
        PlayerPrefs.DeleteKey("IsCookingTutorialCompleted");

        PlayerPrefs.Save();

        HasSavedGame = false;

        Debug.Log("Saved Game Deleted!");
    }
}
