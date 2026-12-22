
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

    public UnityEngine.UI.Image bowlDisplay;

    public Sprite emptyBowl;
    public Sprite bihunBowl;
    public Sprite brothBowl;
    public Sprite prawnBowl;
    public Sprite eggStripsBowl;
    public Sprite completedLaksa;

    private List<string> selectedIngredients = new List<string>();
    private bool brothReady = false;
    private bool isCooking = false;

    public int brothServings = 2;
    private int remainingServings = 0;

    public void SelectIngredient(string ingredient)
    {

        FindAnyObjectByType<TrashManager>().SelectLaksa();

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

            selectedIngredients.Add("Bihun");
            bowlDisplay.sprite = bihunBowl;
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
        }

        cookingText.text = "Selected Ingredients:\n" +
                           string.Join(", ", selectedIngredients);
    }

    private void Start()
    {
        brothServings = Mathf.Max(1, brothServings);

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

        StartCoroutine(CookBroth());
    }

    public void ServeBroth()
    {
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

        cookingText.text = "Selected Ingredients:\n" +
                           string.Join(", ", selectedIngredients);
    }

    private IEnumerator CookBroth()
    {
        isCooking = true;

        float cookingTime = 10f;
        float totalCookingTime = cookingTime;

        cookingIndicator.SetActive(true);
        cookingProgressBar.value = 0f;

        while (cookingTime > 0)
        {
            stoveTimerText.text = "Cooking Laksa broth...\n" +
                                  Mathf.Ceil(cookingTime) + "s";

            cookingProgressBar.value =
                1f - (cookingTime / totalCookingTime);

            yield return new WaitForSeconds(1f);

            cookingTime -= 1f;
        }

        cookingProgressBar.value = 1f;

        brothReady = true;
        isCooking = false;

        remainingServings = brothServings;
        laksaPotImage.sprite = fullPot;

        stoveTimerText.text = "Laksa broth is ready!";

        cookingIndicator.SetActive(false);
        cookingProgressBar.value = 0f;
    }

    public void ServeLaksa()
    {
        if (!selectedIngredients.Contains("Garnish"))
        {
            cookingText.text = "Laksa is not completed yet!";
            return;
        }

        cookingText.text = "Laksa served to customer!";

        ResetLaksaBowl();
    }

    public void ResetLaksaBowl()
    {
        selectedIngredients.Clear();
        bowlDisplay.sprite = emptyBowl;

        cookingText.text = "Ready to prepare another Laksa!";
    }

    public void DiscardLaksa()
    {
        ResetLaksaBowl();
        cookingText.text = "Laksa discarded!";
    }
}
