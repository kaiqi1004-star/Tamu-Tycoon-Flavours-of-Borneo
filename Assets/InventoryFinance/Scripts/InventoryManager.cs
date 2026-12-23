using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Ingredient Inventory")]
    public int laksaPortions = 0;

    [Header("Pack Settings")]
    public int portionsPerPack = 5;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log("Inventory System Started!");
    }

    public void AddIngredientPack()
    {
        laksaPortions += portionsPerPack;

        Debug.Log(
            "Ingredients added! Current Laksa portions: " +
            laksaPortions
        );
    }

    public bool UseLaksaIngredients()
    {
        if (laksaPortions <= 0)
        {
            Debug.Log("Not enough ingredients to prepare Laksa!");
            return false;
        }

        laksaPortions--;

        Debug.Log(
            "Laksa ingredients used. Remaining portions: " +
            laksaPortions
        );

        return true;
    }

    public void TestUseLaksa()
    {
        UseLaksaIngredients();
    }

    private int dayStartingLaksaPortions;

    public void SaveDayStart()
    {
        dayStartingLaksaPortions = laksaPortions;
    }

    public void RestoreDayStart()
    {
        laksaPortions = dayStartingLaksaPortions;

        Debug.Log("Ingredient stock restored!");
    }

}