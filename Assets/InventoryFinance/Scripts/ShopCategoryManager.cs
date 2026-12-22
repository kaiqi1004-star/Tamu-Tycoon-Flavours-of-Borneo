using UnityEngine;

public class ShopCategoryManager : MonoBehaviour
{
    public GameObject foodPanel;
    public GameObject ingredientsPanel;
    public GameObject equipmentPanel;

    private void Start()
    {
        ShowFood();
    }

    public void ShowFood()
    {
        SetPanels(true, false, false);
    }

    public void ShowIngredients()
    {
        SetPanels(false, true, false);
    }

    public void ShowEquipment()
    {
        SetPanels(false, false, true);
    }

    private void SetPanels(
        bool food,
        bool ingredients,
        bool equipment)
    {
        if (foodPanel != null)
            foodPanel.SetActive(food);

        if (ingredientsPanel != null)
            ingredientsPanel.SetActive(ingredients);

        if (equipmentPanel != null)
            equipmentPanel.SetActive(equipment);
    }
}