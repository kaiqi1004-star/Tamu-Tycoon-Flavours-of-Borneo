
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

    public string[] RequiredActions =
    {
        "Bowl",
        "RiceVermicelli",
        "LaksaBroth",
        "Prawn",
        "EggStrips",
        "Garnish",
        "Cook",
        "Serve"
    };

    [TextArea(2, 4)]
    public string[] Instructions =
    {
        "Tap the bowl to begin preparing Laksa Sarawak.",
        "Add the rice vermicelli.",
        "Add the laksa broth.",
        "Add the prawns.",
        "Add the egg strips.",
        "Add the garnish.",
        "Cook the Laksa Sarawak and wait until it is ready.",
        "Serve the completed Laksa Sarawak to the customer."
    };

    public void StartCookingTutorial()
    {
        CurrentStep = 0;
        IsCookingTutorialActive = true;
        IsCookingTutorialCompleted = false;

        TutorialPanel.SetActive(true);
        DialoguePanel.SetActive(false);
        CookingTutorialPanel.SetActive(true);

        Image background = TutorialPanel.GetComponent<Image>();

        if (background != null)
        {
            background.enabled = false;
        }

        UpdateInstruction();
    }

    public void PerformAction(string ActionName)
    {
        if (!IsCookingTutorialActive)
            return;

        if (ActionName == RequiredActions[CurrentStep])
        {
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
        else
        {
            Debug.Log("Follow the Mentor's instruction first!");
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

        CookingTutorialPanel.SetActive(false);
        TutorialPanel.SetActive(false);
        DialoguePanel.SetActive(true);

        Image background = TutorialPanel.GetComponent<Image>();

        if (background != null)
        {
            background.enabled = true;
        }

        Debug.Log("Cooking Tutorial Completed!");
    }
}
