
using UnityEngine;

public class FinanceManager : MonoBehaviour
{
    // Make FinanceManager accessible from other scripts.
    public static FinanceManager Instance { get; private set; }

    [Header("Player Money")]
    public float startingBalance = 100f;
    public float balance;

    [Header("Daily Financial Records")]
    public float dailyRevenue;
    public float dailyTips;
    public float ingredientCosts;
    public float equipmentCosts;
    public float dailyRent = 10f;
    public float dailyProfit;

    private bool dayEnded = false;

    private void Awake()
    {
        // Prevent multiple FinanceManager objects.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Set the starting money.
        balance = startingBalance;

        Debug.Log("Finance System Started!");
        Debug.Log("Starting Balance: RM" + balance);
    }

    // Record money earned from selling food.
    public void AddRevenue(float amount)
    {
        if (dayEnded || amount <= 0)
            return;

        dailyRevenue += amount;
        balance += amount;

        Debug.Log("Revenue Added: RM" + amount);
        Debug.Log("Current Balance: RM" + balance);
    }

    // Record tips received from customers.
    public void AddTips(float amount)
    {
        if (dayEnded || amount <= 0)
            return;

        dailyTips += amount;
        balance += amount;

        Debug.Log("Tips Added: RM" + amount);
        Debug.Log("Current Balance: RM" + balance);
    }

    // Purchase ingredients.
    public bool BuyIngredients(float amount)
    {
        if (dayEnded || amount <= 0)
            return false;

        if (balance < amount)
        {
            Debug.Log("Not enough money to buy ingredients!");
            return false;
        }

        balance -= amount;
        ingredientCosts += amount;

        Debug.Log("Ingredients Purchased: RM" + amount);
        Debug.Log("Remaining Balance: RM" + balance);

        return true;
    }

    // Purchase or upgrade equipment.
    public bool BuyEquipment(float amount)
    {
        if (dayEnded || amount <= 0)
            return false;

        if (balance < amount)
        {
            Debug.Log("Not enough money to purchase equipment!");
            return false;
        }

        balance -= amount;
        equipmentCosts += amount;

        Debug.Log("Equipment Purchased: RM" + amount);
        Debug.Log("Remaining Balance: RM" + balance);

        return true;
    }

    // Calculate the financial result at the end of the day.
    public void EndDay()
    {
        if (dayEnded)
        {
            Debug.Log("The day has already ended!");
            return;
        }

        dailyProfit = dailyRevenue + dailyTips
                      - ingredientCosts - dailyRent;

        balance -= dailyRent;
        dayEnded = true;

        Debug.Log("========== DAILY FINANCIAL REPORT ==========");
        Debug.Log("Daily Revenue: RM" + dailyRevenue);
        Debug.Log("Daily Tips: RM" + dailyTips);
        Debug.Log("Ingredient Costs: RM" + ingredientCosts);
        Debug.Log("Equipment Costs: RM" + equipmentCosts);
        Debug.Log("Daily Rent: RM" + dailyRent);
        Debug.Log("Daily Profit: RM" + dailyProfit);
        Debug.Log("Final Balance: RM" + balance);
        Debug.Log("============================================");
    }

    // Prepare financial records for a new business day.
    public void StartNewDay()
    {
        dailyRevenue = 0f;
        dailyTips = 0f;
        ingredientCosts = 0f;
        equipmentCosts = 0f;
        dailyProfit = 0f;

        dayEnded = false;

        Debug.Log("A new business day has started!");
        Debug.Log("Current Balance: RM" + balance);
    }
}
