
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Pause UI")]
    public GameObject pausePanel;
    public GameObject pauseCard;
    public GameObject exitConfirmCard;

    public bool IsPaused = false;

    void Start()
    {
        ResumeGame();
    }

    public void PauseGame()
    {
        if (IsPaused || pausePanel == null)
            return;

        IsPaused = true;

        pausePanel.SetActive(true);
        pauseCard.SetActive(true);
        exitConfirmCard.SetActive(false);

        Time.timeScale = 0f;

        Debug.Log("Game Paused");
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Debug.Log("Game Resumed");
    }

    public void ShowExitConfirmation()
    {
        pauseCard.SetActive(false);
        exitConfirmCard.SetActive(true);
    }

    public void CancelExit()
    {
        exitConfirmCard.SetActive(false);
        pauseCard.SetActive(true);
    }

    public void ConfirmExit()
    {
        if (FinanceManager.Instance != null)
            FinanceManager.Instance.RestoreDayStart();

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.RestoreDayStart();

        IsPaused = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenuScene");
    }

    void OnDestroy()
    {
        if (IsPaused)
            Time.timeScale = 1f;
    }
}
