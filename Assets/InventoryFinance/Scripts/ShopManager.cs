using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Financial Display")]
    public TMP_Text balanceText;
    public TMP_Text ingredientCostsText;
    public TMP_Text stockText;

    [Header("Purchase Buttons")]
    public Button buyTehButton;
    public Button upgradeStoveButton;
    public Button buyKekLapisButton;
    public Button buyIngredientsButton;

    [Header("Status Message")]
    public TMP_Text statusText;

    [Header("Ingredient Settings")]
    public float ingredientPackPrice = 15f;

    private void Start()
    {
        ShowMessage("Welcome to Tamu Shop!");
        RefreshShopUI();
    }

    private void Update()
    {
        RefreshShopUI();
    }

    private void RefreshShopUI()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        // Update current balance.
        if (balanceText != null)
        {
            balanceText.text =
                "BALANCE: RM" +
                finance.balance.ToString("F2");
        }

        // Update accumulated ingredient spending.
        if (ingredientCostsText != null)
        {
            ingredientCostsText.text =
                "Today's Ingredient Spending: RM" +
                finance.ingredientCosts.ToString("F2");
        }

        if (stockText != null && InventoryManager.Instance != null)
        {
            stockText.text =
                "Laksa Stock: " +
                InventoryManager.Instance.laksaPortions +
                " portions";
        }

        // Disable items that have already been purchased.
        if (buyTehButton != null)
        {
            buyTehButton.interactable =
                !finance.tehCPengUnlocked;
        }

        if (upgradeStoveButton != null)
        {
            upgradeStoveButton.interactable =
                !finance.stoveUpgraded;
        }

        if (buyKekLapisButton != null)
        {
            buyKekLapisButton.interactable =
                !finance.kekLapisUnlocked;
        }
    }



    public void BuyTehCPeng()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
        {
            ShowMessage("Finance system unavailable!");
            return;
        }

        if (finance.tehCPengUnlocked)
        {
            ShowMessage("Teh C Peng already unlocked!");
            return;
        }

        if (finance.balance < finance.tehCPengUnlockCost)
        {
            ShowMessage("Not enough money to unlock Teh C Peng!");
            return;
        }

        finance.UnlockTehCPeng();

        if (finance.tehCPengUnlocked)
            ShowMessage("Teh C Peng unlocked successfully!");

        RefreshShopUI();
    }

    public void BuyStoveUpgrade()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
        {
            ShowMessage("Finance system unavailable!");
            return;
        }

        if (finance.stoveUpgraded)
        {
            ShowMessage("Stove already upgraded!");
            return;
        }

        if (finance.balance < finance.stoveUpgradeCost)
        {
            ShowMessage("Not enough money to upgrade stove!");
            return;
        }

        finance.UpgradeStove();

        if (finance.stoveUpgraded)
            ShowMessage("Stove upgraded successfully!");

        RefreshShopUI();
    }

    public void BuyKekLapis()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
        {
            ShowMessage("Finance system unavailable!");
            return;
        }

        if (finance.kekLapisUnlocked)
        {
            ShowMessage("Kek Lapis already unlocked!");
            return;
        }

        if (finance.balance < finance.kekLapisUnlockCost)
        {
            ShowMessage("Not enough money to unlock Kek Lapis!");
            return;
        }

        finance.UnlockKekLapis();

        if (finance.kekLapisUnlocked)
            ShowMessage("Kek Lapis unlocked successfully!");

        RefreshShopUI();
    }

    public void BuyIngredients()
    {
        FinanceManager finance = FinanceManager.Instance;
        InventoryManager inventory = InventoryManager.Instance;

        if (finance == null || inventory == null)
        {
            ShowMessage("Finance or inventory system unavailable!");
            return;
        }

        if (finance.BuyIngredients(ingredientPackPrice))
        {
            inventory.AddIngredientPack();

            ShowMessage(
                "Ingredient Pack purchased! +" +
                inventory.portionsPerPack +
                " Laksa portions."
            );
        }
        else
        {
            ShowMessage("Not enough money to buy ingredients!");
        }

        RefreshShopUI();
    }

    private void ShowMessage(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }

        Debug.Log(message);
    }
}