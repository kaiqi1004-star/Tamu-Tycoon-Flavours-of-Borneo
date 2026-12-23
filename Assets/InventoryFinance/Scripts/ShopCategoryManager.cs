using UnityEngine;

public class ShopCategoryManager : MonoBehaviour
{
    [Header("Category Panels")]
    public GameObject foodPanel;
    public GameObject ingredientsPanel;
    public GameObject equipmentPanel;

    private void Start()
    {
        ShowFood();
    }

    public void ShowFood()
    {
        Debug.Log("FOOD CATEGORY CLICKED");
        ShowCategory(0);
    }

    public void ShowIngredients()
    {
        Debug.Log("INGREDIENTS CATEGORY CLICKED");
        ShowCategory(1);
    }

    public void ShowEquipment()
    {
        Debug.Log("EQUIPMENT CATEGORY CLICKED");
        ShowCategory(2);
    }

    private void ShowCategory(int category)
    {
        if (foodPanel != null)
            foodPanel.SetActive(category == 0);

        if (ingredientsPanel != null)
            ingredientsPanel.SetActive(category == 1);

        if (equipmentPanel != null)
            equipmentPanel.SetActive(category == 2);
    }
}