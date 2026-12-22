
using UnityEngine;

public class TrashManager : MonoBehaviour
{
    public CookingManager cookingManager;
    public CakeManager cakeManager;
    public DrinkManager drinkManager;

    private string lastSelectedItem = "";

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
