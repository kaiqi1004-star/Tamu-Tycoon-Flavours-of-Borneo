
using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public GameObject TutorialPanel;

    public TMP_Text DialogueText;
    public TMP_Text StepText;

    public GameObject NextButton;
    public GameObject FinishButton;

    public int CurrentStep = 0;
    public bool IsTutorialCompleted = false;

    [TextArea(3, 5)]
    public string[] Dialogues =
    {
        "Welcome to your very own food stall! I will guide you through your first business day.",

        "Your goal is to serve customers, earn money and grow your food stall.",

        "Pay attention to customer orders and prepare the correct food before they lose patience.",

        "Start with Laksa Sarawak. As your business grows, you can unlock new food and upgrade your equipment.",

        "Ready to begin? Let's get your food stall ready for business!"
    };

    public void StartTutorial()
    {
        CurrentStep = 0;
        IsTutorialCompleted = false;

        TutorialPanel.SetActive(true);

        UpdateDialogue();
    }

    public void NextDialogue()
    {
        if (CurrentStep < Dialogues.Length - 1)
        {
            CurrentStep++;
            UpdateDialogue();
        }
    }

    private void UpdateDialogue()
    {
        DialogueText.text = Dialogues[CurrentStep];

        StepText.text =
            (CurrentStep + 1) + "/" + Dialogues.Length;

        bool isLastStep =
            CurrentStep == Dialogues.Length - 1;

        NextButton.SetActive(!isLastStep);
        FinishButton.SetActive(isLastStep);
    }

    public void SkipTutorial()
    {
        FinishTutorial();
    }

    public void FinishTutorial()
    {
        IsTutorialCompleted = true;

        TutorialPanel.SetActive(false);

        Debug.Log("Mentor introduction completed!");
    }
}
