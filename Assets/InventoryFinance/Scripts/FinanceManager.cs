
using UnityEngine;

public class FinanceManager : MonoBehaviour
{
    // Make FinanceManager accessible from other scripts.
    public static FinanceManager Instance { get; private set; }

    [Header("Food Selling Prices")]
    public float laksaPrice = 8f;
    public float tehCPengPrice = 3f;
    public float kekLapisPrice = 12f;

    [Header("Shop Purchase Prices")]
    public float tehCPengUnlockCost = 30f;
    public float stoveUpgradeCost = 50f;
    public float kekLapisUnlockCost = 80f;

    [Header("Purchased Upgrades")]
    public bool tehCPengUnlocked = false;
    public bool stoveUpgraded = false;
    public bool kekLapisUnlocked = false;

    [Header("Player Money")]
    public float startingBalance = 100f;
    public float balance;

    [Header("Daily Financial Records")]
    public float dailyRevenue;
    public float dailyTips;
    public float ingredientCosts;
    public float equipmentCosts;
    public float dailyRent = 50f;
    public float dailyProfit;

    [Header("Retry Day Data")]
    private float dayStartingBalance;
    private bool dayStartingTehUnlocked;
    private bool dayStartingStoveUpgraded;
    private bool dayStartingKekLapisUnlocked;

    [Header("Progression")]
    public int currentDay = 1;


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
        SaveDayStart();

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

    // Temporary testing methods

    public void TestAddRevenue()
    {
        AddRevenue(20f);
    }

    public void TestAddTips()
    {
        AddTips(5f);
    }

    public void TestBuyIngredients()
    {
        BuyIngredients(15f);
    }

    public void TestBuyEquipment()
    {
        BuyEquipment(50f);
    }

    public void TestEndDay()
    {
        EndDay();
    }

    public void TestStartNewDay()
    {
        StartNewDay();
    }

    // Sell Laksa Sarawak
    public void SellLaksa()
    {
        AddRevenue(laksaPrice);
    }

    // Sell Teh C Peng Special
    public void SellTehCPeng()
    {
        if (!tehCPengUnlocked)
        {
            Debug.Log("Teh C Peng is still locked!");
            return;
        }

        AddRevenue(tehCPengPrice);
    }

    // Sell Kek Lapis Sarawak
    public void SellKekLapis()
    {
        if (!kekLapisUnlocked)
        {
            Debug.Log("Kek Lapis is still locked!");
            return;
        }

        AddRevenue(kekLapisPrice);
    }

    public void UnlockTehCPeng()
    {
        if (tehCPengUnlocked)
        {
            Debug.Log("Teh C Peng already unlocked!");
            return;
        }

        if (BuyEquipment(tehCPengUnlockCost))
        {
            tehCPengUnlocked = true;
            Debug.Log("Teh C Peng unlocked!");
        }
    }

    public void UpgradeStove()
    {
        if (stoveUpgraded)
        {
            Debug.Log("Stove already upgraded!");
            return;
        }

        if (BuyEquipment(stoveUpgradeCost))
        {
            stoveUpgraded = true;
            Debug.Log("Stove upgraded!");
        }
    }

    public void UnlockKekLapis()
    {
        if (kekLapisUnlocked)
        {
            Debug.Log("Kek Lapis already unlocked!");
            return;
        }

        if (BuyEquipment(kekLapisUnlockCost))
        {
            kekLapisUnlocked = true;
            Debug.Log("Kek Lapis unlocked!");
        }
    }

    // Check whether the business has run out of money.
    public bool IsBusinessBankrupt()
    {
        return balance <= 0f;
    }

    public void SaveDayStart()
    {
        dayStartingBalance = balance;

        dayStartingTehUnlocked = tehCPengUnlocked;
        dayStartingStoveUpgraded = stoveUpgraded;
        dayStartingKekLapisUnlocked = kekLapisUnlocked;

        Debug.Log("Day starting state saved!");
    }

    public void RestoreDayStart()
    {
        balance = dayStartingBalance;

        tehCPengUnlocked = dayStartingTehUnlocked;
        stoveUpgraded = dayStartingStoveUpgraded;
        kekLapisUnlocked = dayStartingKekLapisUnlocked;

        StartNewDay();

        Debug.Log("Day starting state restored!");
    }
    public void TestBusinessFailure()
    {
        if (IsBusinessBankrupt())
        {
            Debug.Log("BUSINESS FAILED: Balance is RM0 or below.");
        }
        else
        {
            Debug.Log("Business is still operating.");
        }
    }
    public void ResetForNewGame()
    {
        currentDay = 1;

        balance = startingBalance;

        tehCPengUnlocked = false;
        stoveUpgraded = false;
        kekLapisUnlocked = false;

        StartNewDay();

        SaveDayStart();

        Debug.Log("Finance reset for new game!");
    }
}
