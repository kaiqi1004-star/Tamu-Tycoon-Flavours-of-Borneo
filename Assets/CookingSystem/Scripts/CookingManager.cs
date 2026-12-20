
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class CookingManager : MonoBehaviour
{
    public TMP_Text cookingText;
    public TMP_Text stoveTimerText;

    private List<string> selectedIngredients = new List<string>();
    private bool brothReady = false;
    private bool isCooking = false;

    public void SelectIngredient(string ingredient)
    {
        if (selectedIngredients.Contains(ingredient))
            return;

        if (ingredient == "Laksa Broth" && !brothReady)
        {
            stoveTimerText.text = "Cook the broth first!";
            return;
        }

        selectedIngredients.Add(ingredient);
        cookingText.text = "Selected Ingredients:\n" +
                           string.Join(", ", selectedIngredients);
    }

    public void StartCookingBroth()
    {
        if (isCooking || brothReady)
            return;

        StartCoroutine(CookBroth());
    }

    private IEnumerator CookBroth()
    {
        isCooking = true;
        float cookingTime = 10f;

        while (cookingTime > 0)
        {
            stoveTimerText.text = "Cooking Laksa broth...\n" +
                               Mathf.Ceil(cookingTime) + "s";

            yield return new WaitForSeconds(1f);
            cookingTime -= 1f;
        }

        brothReady = true;
        isCooking = false;

        stoveTimerText.text = "Laksa broth is ready!";
    }
}
