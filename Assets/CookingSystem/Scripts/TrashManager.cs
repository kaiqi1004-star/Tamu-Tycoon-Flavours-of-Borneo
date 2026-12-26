using UnityEngine;

public class TrashManager : MonoBehaviour
{
    public CookingManager cookingManager;
    public CakeManager cakeManager;
    public DrinkManager drinkManager;

    [Header("Cooking Tutorial")]
    public CookingTutorialManager cookingTutorialManager;

    private string lastSelectedItem = "";

    private void Start()
    {
        if (cookingTutorialManager == null)
        {
            cookingTutorialManager =
                FindAnyObjectByType<CookingTutorialManager>();
        }
    }

    public void SelectLaksa()
    {
        lastSelectedItem = "Laksa";
    }

    public void SelectCake()
    {
        lastSelectedItem = "Cake";
    }

    public void SelectDrink()
    {
        lastSelectedItem = "Drink";
    }

    public void DiscardLastItem()
    {
        // Prevent discarding food during cooking tutorial.
        if (cookingTutorialManager != null &&
            cookingTutorialManager.IsCookingTutorialActive)
        {
            Debug.Log("Complete or skip the tutorial first!");
            return;
        }

        switch (lastSelectedItem)
        {
            case "Laksa":
                cookingManager.DiscardLaksa();
                break;

            case "Cake":
                cakeManager.DiscardCake();
                break;

            case "Drink":
                drinkManager.DiscardDrink();
                break;

            default:
                Debug.Log("Nothing to discard!");
                break;
        }

        lastSelectedItem = "";
    }
}