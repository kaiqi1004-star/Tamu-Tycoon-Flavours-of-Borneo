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
        if (!SaveProgress())
            return;

        if (TutorialManager != null)
        {
            PlayerPrefs.SetInt(
                "IsTutorialCompleted",
                TutorialManager.IsTutorialCompleted ? 1 : 0
            );
        }

        if (CookingTutorialManager != null)
        {
            PlayerPrefs.SetInt(
                "IsCookingTutorialCompleted",
                CookingTutorialManager.IsCookingTutorialCompleted ? 1 : 0
            );
        }

        PlayerPrefs.Save();

        HasSavedGame = true;
    }

    public static bool SaveProgress()
    {
        FinanceManager finance = FinanceManager.Instance;
        InventoryManager inventory = InventoryManager.Instance;

        if (finance == null || inventory == null)
        {
            Debug.LogWarning("Cannot save: Managers are missing!");
            return false;
        }

        PlayerPrefs.SetInt("HasSavedGame", 1);

        PlayerPrefs.SetInt(
            "CurrentDay",
            Mathf.Clamp(finance.currentDay, 1, 4)
        );

        PlayerPrefs.SetFloat("Balance", finance.balance);

        PlayerPrefs.SetInt(
            "TehCPengUnlocked",
            finance.tehCPengUnlocked ? 1 : 0
        );

        PlayerPrefs.SetInt(
            "StoveUpgraded",
            finance.stoveUpgraded ? 1 : 0
        );

        PlayerPrefs.SetInt(
            "KekLapisUnlocked",
            finance.kekLapisUnlocked ? 1 : 0
        );

        PlayerPrefs.SetInt(
            "LaksaPortions",
            inventory.laksaPortions
        );

        PlayerPrefs.SetFloat(
            "IngredientCosts",
            finance.ingredientCosts
        );

        PlayerPrefs.SetFloat(
            "EquipmentCosts",
            finance.equipmentCosts
        );

        PlayerPrefs.Save();

        Debug.Log("Game Progress Saved!");

        return true;
    }

    public static bool LoadProgress()
    {
        if (PlayerPrefs.GetInt("HasSavedGame", 0) == 0)
            return false;

        FinanceManager finance = FinanceManager.Instance;
        InventoryManager inventory = InventoryManager.Instance;

        if (finance == null || inventory == null)
        {
            Debug.LogWarning("Cannot load: Managers are missing!");
            return false;
        }

        finance.currentDay = Mathf.Clamp(
            PlayerPrefs.GetInt("CurrentDay", 1),
            1,
            4
        );

        finance.balance = PlayerPrefs.GetFloat(
            "Balance",
            finance.startingBalance
        );

        finance.tehCPengUnlocked =
            PlayerPrefs.GetInt("TehCPengUnlocked", 0) == 1;

        finance.stoveUpgraded =
            PlayerPrefs.GetInt("StoveUpgraded", 0) == 1;

        finance.kekLapisUnlocked =
            PlayerPrefs.GetInt("KekLapisUnlocked", 0) == 1;

        inventory.laksaPortions = PlayerPrefs.GetInt(
            "LaksaPortions",
            inventory.startingLaksaPortions
        );

        finance.StartNewDay();

        finance.ingredientCosts =
            PlayerPrefs.GetFloat("IngredientCosts", 0f);

        finance.equipmentCosts =
            PlayerPrefs.GetFloat("EquipmentCosts", 0f);

        finance.SaveDayStart();
        inventory.SaveDayStart();

        Debug.Log("Game Loaded! Day " + finance.currentDay);

        return true;
    }

    public void LoadGame()
    {
        if (!LoadProgress())
            return;

        if (DayManager != null)
        {
            DayManager.SyncDayFromFinance();
        }

        if (TutorialManager != null)
        {
            TutorialManager.IsTutorialCompleted =
                PlayerPrefs.GetInt("IsTutorialCompleted", 0) == 1;
        }

        if (CookingTutorialManager != null)
        {
            CookingTutorialManager.IsCookingTutorialCompleted =
                PlayerPrefs.GetInt(
                    "IsCookingTutorialCompleted", 0
                ) == 1;
        }

        HasSavedGame = true;
    }

    public static void ClearProgress()
    {
        string[] keys =
        {
            "HasSavedGame",
            "CurrentDay",
            "Balance",
            "TehCPengUnlocked",
            "StoveUpgraded",
            "KekLapisUnlocked",
            "LaksaPortions",
            "IngredientCosts",
            "EquipmentCosts",
            "IsTutorialCompleted",
            "IsCookingTutorialCompleted"
        };

        foreach (string key in keys)
        {
            PlayerPrefs.DeleteKey(key);
        }

        LastBusinessReport.Clear();

        PlayerPrefs.Save();

        Debug.Log("Saved Game Deleted!");
    }

    public void DeleteSave()
    {
        ClearProgress();
        HasSavedGame = false;
    }
}