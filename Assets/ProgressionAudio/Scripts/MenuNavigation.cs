using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour
{
    public Button ContinueButton;

    private void Start()
    {
        ContinueButton.interactable =
            PlayerPrefs.GetInt("HasSavedGame", 0) == 1;
    }

    public void StartNewGame()
    {
        PlayerPrefs.DeleteKey("HasSavedGame");
        PlayerPrefs.DeleteKey("CurrentDay");
        PlayerPrefs.DeleteKey("IsTutorialCompleted");
        PlayerPrefs.DeleteKey("IsCookingTutorialCompleted");

        PlayerPrefs.Save();

        ContinueButton.interactable = false;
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
            SceneManager.LoadScene("FoodStallScene");
        }
    }
}