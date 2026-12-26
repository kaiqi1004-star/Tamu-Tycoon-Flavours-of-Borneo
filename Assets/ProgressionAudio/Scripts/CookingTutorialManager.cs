
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CookingTutorialManager : MonoBehaviour
{
    public GameObject TutorialPanel;
    public GameObject DialoguePanel;
    public GameObject CookingTutorialPanel;

    public TMP_Text InstructionText;
    public TMP_Text CookingStepText;

    public int CurrentStep = 0;
    public bool IsCookingTutorialActive = false;
    public bool IsCookingTutorialCompleted = false;

    private void Awake()
    {
        IsCookingTutorialCompleted =
            PlayerPrefs.GetInt(
                "IsCookingTutorialCompleted", 0
            ) == 1;
    }

    public string[] RequiredActions =
{
    "RiceVermicelli",
    "Cook",
    "LaksaBroth",
    "Prawn",
    "EggStrips",
    "Garnish",
    "Serve"
};

    [TextArea(2, 4)]
    public string[] Instructions =
    {
    "Tap the rice vermicelli to begin preparing Laksa.",
    "Tap the stove and wait for the broth to finish cooking.",
    "Tap the stove again to add broth to the bowl.",
    "Tap the prawns to add them to the bowl.",
    "Tap the egg strips to add them to the bowl.",
    "Add the garnish to complete your Laksa Sarawak.",
    "Select a customer's order, then tap the completed Laksa to serve."
};

    public void StartCookingTutorial()
    {
        if (IsCookingTutorialCompleted ||
            IsCookingTutorialActive)
            return;

        if (FinanceManager.Instance != null &&
            FinanceManager.Instance.currentDay != 1)
            return;

        CurrentStep = 0;
        IsCookingTutorialActive = true;
        IsCookingTutorialCompleted = false;

        TutorialPanel.SetActive(true);
        DialoguePanel.SetActive(false);
        CookingTutorialPanel.SetActive(true);

        Image background =
            TutorialPanel.GetComponent<Image>();

        if (background != null)
        {
            background.enabled = false;
        }

        UpdateInstruction();
    }
    public bool CanPerformAction(string actionName)
    {
        // Allow normal gameplay outside the tutorial.
        if (!IsCookingTutorialActive)
            return true;

        if (CurrentStep < 0 ||
            CurrentStep >= RequiredActions.Length)
            return false;

        // Only allow the current tutorial action.
        if (actionName == RequiredActions[CurrentStep])
            return true;

        Debug.Log("Follow the Mentor's instruction first!");

        return false;
    }
    public void PerformAction(string ActionName)
    {
        if (!IsCookingTutorialActive)
            return;

        if (!CanPerformAction(ActionName))
            return;

        CurrentStep++;

        if (CurrentStep >= RequiredActions.Length)
        {
            CompleteCookingTutorial();
        }
        else
        {
            UpdateInstruction();
        }
    }

    private void UpdateInstruction()
    {
        InstructionText.text = Instructions[CurrentStep];

        CookingStepText.text =
            "Step " + (CurrentStep + 1) +
            "/" + RequiredActions.Length;
    }

    public void SkipCookingTutorial()
    {
        CompleteCookingTutorial();
    }

    public void CompleteCookingTutorial()
    {
        IsCookingTutorialActive = false;
        IsCookingTutorialCompleted = true;

        // Save tutorial completion status.
        PlayerPrefs.SetInt(
            "IsCookingTutorialCompleted", 1
        );

        PlayerPrefs.Save();

        CookingTutorialPanel.SetActive(false);
        TutorialPanel.SetActive(false);
        DialoguePanel.SetActive(true);

        Image background =
            TutorialPanel.GetComponent<Image>();

        if (background != null)
        {
            background.enabled = true;
        }

        Debug.Log("Cooking Tutorial Completed!");
    }
}
