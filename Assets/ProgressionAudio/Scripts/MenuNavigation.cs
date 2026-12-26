using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour
{
    public Button ContinueButton;
    public static bool ShouldLoadSavedGame = false;
    private void Start()
    {
        if (ContinueButton != null)
        {
            ContinueButton.interactable =
                PlayerPrefs.GetInt("HasSavedGame", 0) == 1;
        }
    }

    public void StartNewGame()
    {
        ShouldLoadSavedGame = false;
        SaveManager.ClearProgress();

        if (FinanceManager.Instance != null)
        {
            FinanceManager finance = FinanceManager.Instance;

            finance.currentDay = 1;
            finance.balance = finance.startingBalance;

            finance.tehCPengUnlocked = false;
            finance.stoveUpgraded = false;
            finance.kekLapisUnlocked = false;

            finance.StartNewDay();
            finance.SaveDayStart();
        }

        if (InventoryManager.Instance != null)
        {
            InventoryManager inventory = InventoryManager.Instance;

            inventory.laksaPortions =
                inventory.startingLaksaPortions;

            inventory.SaveDayStart();
        }

        if (ContinueButton != null)
            ContinueButton.interactable = false;

        Debug.Log("New Game Started!");
    }

    public void OpenFoodStall()
    {
        PlayerPrefs.SetInt("HasSavedGame", 1);
        PlayerPrefs.SetInt("CurrentDay", 1);
        PlayerPrefs.SetInt("IsTutorialCompleted", 1);
        PlayerPrefs.SetInt("IsCookingTutorialCompleted", 0);

        PlayerPrefs.Save();

        SceneManager.LoadScene("FoodStallScene");
    }

    public void ContinueGame()
    {
        if (PlayerPrefs.GetInt("HasSavedGame", 0) == 1)
        {
            ShouldLoadSavedGame = true;

            SceneManager.LoadScene("FoodStallScene");
        }
    }
}