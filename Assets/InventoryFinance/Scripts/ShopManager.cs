
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Financial Display")]
    public TMP_Text balanceText;
    public TMP_Text ingredientCostsText;
    public TMP_Text stockText;
    public TMP_Text tehCPengPriceText;
    public TMP_Text kekLapisPriceText;
    public TMP_Text stovePriceText;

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

        // Update balance.
        if (balanceText != null)
        {
            balanceText.text =
                "BALANCE: RM" +
                finance.balance.ToString("F2");
        }

        // Update ingredient spending.
        if (ingredientCostsText != null)
        {
            ingredientCostsText.text =
                "Today's Ingredient Spending: RM" +
                finance.ingredientCosts.ToString("F2");
        }

        // Update Laksa stock.
        if (stockText != null &&
            InventoryManager.Instance != null)
        {
            stockText.text =
                "Laksa Stock: " +
                InventoryManager.Instance.laksaPortions +
                " portions";
        }

        // Update Teh C Peng label.
        if (tehCPengPriceText != null)
        {
            tehCPengPriceText.text = finance.tehCPengUnlocked
                ? "OWNED"
                : finance.currentDay < 2
                    ? "Available on Day 2"
                    : "UNLOCK: RM" +
                      finance.tehCPengUnlockCost.ToString("0");
        }

        // Update Kek Lapis label.
        if (kekLapisPriceText != null)
        {
            kekLapisPriceText.text = finance.kekLapisUnlocked
                ? "OWNED"
                : finance.currentDay < 4
                    ? "Available on Day 4"
                    : "UNLOCK: RM" +
                      finance.kekLapisUnlockCost.ToString("0");
        }

        // Update Stove label.
        if (stovePriceText != null)
        {
            stovePriceText.text = finance.stoveUpgraded
                ? "OWNED"
                : finance.currentDay < 3
                    ? "Available on Day 3"
                    : "UPGRADE: RM" +
                      finance.stoveUpgradeCost.ToString("0");
        }

        // Update purchase button states.
        UpdatePurchaseButton(
            buyTehButton,
            finance.tehCPengUnlocked,
            finance.currentDay >= 2,
            finance.balance >= finance.tehCPengUnlockCost,
            "UNLOCK"
        );

        UpdatePurchaseButton(
            upgradeStoveButton,
            finance.stoveUpgraded,
            finance.currentDay >= 3,
            finance.balance >= finance.stoveUpgradeCost,
            "UPGRADE"
        );

        UpdatePurchaseButton(
            buyKekLapisButton,
            finance.kekLapisUnlocked,
            finance.currentDay >= 4,
            finance.balance >= finance.kekLapisUnlockCost,
            "UNLOCK"
        );

        if (buyIngredientsButton != null)
        {
            buyIngredientsButton.interactable =
                finance.balance >= ingredientPackPrice;
        }
    }

    private void UpdatePurchaseButton(
        Button button,
        bool owned,
        bool available,
        bool canAfford,
        string purchaseLabel)
    {
        if (button == null)
            return;

        button.interactable =
            !owned && available && canAfford;

        TMP_Text buttonText =
            button.GetComponentInChildren<TMP_Text>(true);

        if (buttonText != null)
        {
            if (owned)
                buttonText.text = "OWNED";
            else if (!available)
                buttonText.text = "LOCKED";
            else
                buttonText.text = purchaseLabel;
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

        if (finance.currentDay < 2)
        {
            ShowMessage("Complete Day 1 to unlock Teh C Peng!");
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
        {
            ShowMessage("Teh C Peng unlocked successfully!");
            SaveManager.SaveProgress();
        }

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

        if (finance.currentDay < 3)
        {
            ShowMessage("Complete Day 2 to unlock Stove Upgrade!");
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
        {
            ShowMessage("Stove upgraded successfully!");
            SaveManager.SaveProgress();
        }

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

        if (finance.currentDay < 4)
        {
            ShowMessage("Complete Day 3 to unlock Kek Lapis!");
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
        {
            ShowMessage("Kek Lapis unlocked successfully!");
            SaveManager.SaveProgress();
        }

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
            SaveManager.SaveProgress();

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
            statusText.text = message;

        Debug.Log(message);
    }
}
