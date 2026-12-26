using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class CookingManager : MonoBehaviour
{
    public TMP_Text cookingText;
    public TMP_Text stoveTimerText;
    public GameObject cookingIndicator;
    public Slider cookingProgressBar;

    public Sprite fullPot;
    public Sprite halfPot;
    public Sprite emptyPot;
    public UnityEngine.UI.Image laksaPotImage;

    public Sprite basicStove;
    public Sprite upgradedStove;
    public Image stoveImage;

    public UnityEngine.UI.Image bowlDisplay;

    public Sprite emptyBowl;
    public Sprite bihunBowl;
    public Sprite brothBowl;
    public Sprite prawnBowl;
    public Sprite eggStripsBowl;
    public Sprite completedLaksa;

    [Header("Report Backgrounds")]
    public Image reportBackgroundImage;
    public Sprite successBackground;
    public Sprite failedBackground;

    private List<string> selectedIngredients = new List<string>();

    private bool brothReady = false;
    private bool isCooking = false;
    private bool IsStoveUpgraded = false;

    public float cookingTime = 10f;

    [Header("Cooking Tutorial")]
    public CookingTutorialManager cookingTutorialManager;

    private bool CanPerformTutorialAction(string action)
    {
        if (cookingTutorialManager == null)
            return true;

        return cookingTutorialManager.CanPerformAction(action);
    }

    private void NotifyTutorial(string action)
    {
        if (cookingTutorialManager != null)
        {
            cookingTutorialManager.PerformAction(action);
        }
    }

    public void SetStoveUpgrade(bool upgraded)
    {
        IsStoveUpgraded = upgraded;

        stoveImage.sprite = upgraded
            ? upgradedStove
            : basicStove;
    }

    public int brothServings = 2;
    private int remainingServings = 0;

    public bool IsLaksaReady
    {
        get { return selectedIngredients.Contains("Garnish"); }
    }

    public void SelectIngredient(string ingredient)
    {
        // Validate tutorial action before changing ingredients.
        string tutorialAction = ingredient;

        if (ingredient == "Bihun")
        {
            tutorialAction = "RiceVermicelli";
        }
        else if (ingredient == "Egg Strips")
        {
            tutorialAction = "EggStrips";
        }

        if (!CanPerformTutorialAction(tutorialAction))
            return;

        TrashManager trashManager =
            FindAnyObjectByType<TrashManager>();

        if (trashManager != null)
        {
            trashManager.SelectLaksa();
        }

        if (selectedIngredients.Contains(ingredient))
            return;

        if (selectedIngredients.Contains("Garnish"))
        {
            cookingText.text = "Laksa is completed!";
            return;
        }

        if (ingredient == "Bihun")
        {
            if (selectedIngredients.Count != 0)
            {
                cookingText.text = "Start with an empty bowl!";
                return;
            }

            if (InventoryManager.Instance == null ||
                !InventoryManager.Instance.UseLaksaIngredients())
            {
                cookingText.text = "Not enough Laksa ingredients!";
                return;
            }

            selectedIngredients.Add("Bihun");
            bowlDisplay.sprite = bihunBowl;

            NotifyTutorial("RiceVermicelli");
        }
        else if (ingredient == "Prawn")
        {
            if (!selectedIngredients.Contains("Laksa Broth"))
            {
                cookingText.text = "Add broth first!";
                return;
            }

            selectedIngredients.Add("Prawn");
            bowlDisplay.sprite = prawnBowl;

            NotifyTutorial("Prawn");
        }
        else if (ingredient == "Egg Strips")
        {
            if (!selectedIngredients.Contains("Prawn"))
            {
                cookingText.text = "Add prawns first!";
                return;
            }

            selectedIngredients.Add("Egg Strips");
            bowlDisplay.sprite = eggStripsBowl;

            NotifyTutorial("EggStrips");
        }
        else if (ingredient == "Garnish")
        {
            if (!selectedIngredients.Contains("Egg Strips"))
            {
                cookingText.text = "Add egg strips first!";
                return;
            }

            selectedIngredients.Add("Garnish");
            bowlDisplay.sprite = completedLaksa;

            NotifyTutorial("Garnish");
        }

        cookingText.text = "Selected Ingredients:\n" +
                           string.Join(", ", selectedIngredients);
    }

    private void Start()
    {
        if (cookingTutorialManager == null)
        {
            cookingTutorialManager =
                FindAnyObjectByType<CookingTutorialManager>();
        }

        brothServings = Mathf.Max(1, brothServings);

        cookingTime = 10f;

        FinanceManager finance = FinanceManager.Instance;

        SetStoveUpgrade(finance != null && finance.stoveUpgraded);

        laksaPotImage.sprite = emptyPot;
        bowlDisplay.sprite = emptyBowl;

        cookingIndicator.SetActive(false);
        cookingProgressBar.value = 0f;
    }

    public void StartCookingBroth()
    {
        if (isCooking)
            return;

        if (brothReady)
        {
            ServeBroth();
            return;
        }

        // Prevent cooking broth before the tutorial allows it.
        if (!CanPerformTutorialAction("Cook"))
            return;

        StartCoroutine(CookBroth());
    }

    public void ServeBroth()
    {
        if (!CanPerformTutorialAction("LaksaBroth"))
            return;

        if (!brothReady || remainingServings <= 0)
        {
            stoveTimerText.text = "Cook the broth first!";
            return;
        }

        if (!selectedIngredients.Contains("Bihun"))
        {
            stoveTimerText.text = "Add bihun to the bowl first!";
            return;
        }

        if (selectedIngredients.Contains("Laksa Broth"))
        {
            stoveTimerText.text = "Broth already added!";
            return;
        }

        selectedIngredients.Add("Laksa Broth");
        remainingServings--;

        bowlDisplay.sprite = brothBowl;

        if (remainingServings == 1)
        {
            laksaPotImage.sprite = halfPot;
        }
        else if (remainingServings == 0)
        {
            laksaPotImage.sprite = emptyPot;
            brothReady = false;
        }

        stoveTimerText.text = "Broth added to bowl!";

        NotifyTutorial("LaksaBroth");

        cookingText.text = "Selected Ingredients:\n" +
                           string.Join(", ", selectedIngredients);
    }

    private IEnumerator CookBroth()
    {
        isCooking = true;

        float currentCookingTime =
            IsStoveUpgraded ? 7f : cookingTime;

        float totalCookingTime = currentCookingTime;

        cookingIndicator.SetActive(true);
        cookingProgressBar.value = 0f;

        while (currentCookingTime > 0)
        {
            stoveTimerText.text = "Cooking Laksa broth...\n" +
                                  Mathf.Ceil(currentCookingTime) + "s";

            cookingProgressBar.value =
                1f - (currentCookingTime / totalCookingTime);

            yield return new WaitForSeconds(1f);

            currentCookingTime -= 1f;
        }

        cookingProgressBar.value = 1f;

        brothReady = true;
        isCooking = false;

        remainingServings = brothServings;
        laksaPotImage.sprite = fullPot;

        stoveTimerText.text = "Laksa broth is ready!";

        NotifyTutorial("Cook");

        cookingIndicator.SetActive(false);
        cookingProgressBar.value = 0f;
    }

    public void ServeLaksa()
    {
        // During tutorial, serving must use CustomerFoodService.
        if (cookingTutorialManager != null &&
            cookingTutorialManager.IsCookingTutorialActive)
        {
            cookingText.text = "Select a customer's order first!";
            return;
        }

        if (!selectedIngredients.Contains("Garnish"))
        {
            cookingText.text = "Laksa is not completed yet!";
            return;
        }

        cookingText.text = "Laksa served to customer!";

        ResetLaksaBowl();
    }

    public bool TryServeLaksa()
    {
        if (!CanPerformTutorialAction("Serve"))
            return false;

        if (!IsLaksaReady)
            return false;

        ResetLaksaBowl();

        return true;
    }

    public void ResetLaksaBowl()
    {
        selectedIngredients.Clear();
        bowlDisplay.sprite = emptyBowl;

        cookingText.text = "Ready to prepare another Laksa!";
    }

    public void DiscardLaksa()
    {
        // Prevent discarding ingredients during tutorial.
        if (cookingTutorialManager != null &&
            cookingTutorialManager.IsCookingTutorialActive)
        {
            cookingText.text =
                "Complete or skip the tutorial first!";

            return;
        }

        ResetLaksaBowl();
        cookingText.text = "Laksa discarded!";
    }
}