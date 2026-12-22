using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Balance")]
    public TMP_Text balanceText;

    [Header("Purchase Buttons")]
    public Button buyTehButton;
    public Button upgradeStoveButton;
    public Button buyKekLapisButton;
    public Button buyIngredientsButton;

    [Header("Status")]
    public TMP_Text statusText;

    private void Update()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        if (balanceText != null)
        {
            balanceText.text =
                "BALANCE: RM" +
                finance.balance.ToString("F2");
        }

        if (buyTehButton != null)
            buyTehButton.interactable = !finance.tehCPengUnlocked;

        if (upgradeStoveButton != null)
            upgradeStoveButton.interactable = !finance.stoveUpgraded;

        if (buyKekLapisButton != null)
            buyKekLapisButton.interactable = !finance.kekLapisUnlocked;
    }

    public void BuyTehCPeng()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        if (finance.tehCPengUnlocked)
        {
            ShowMessage("Teh C Peng already unlocked!");
            return;
        }

        if (finance.balance < finance.tehCPengUnlockCost)
        {
            ShowMessage("Not enough money!");
            return;
        }

        finance.UnlockTehCPeng();
        ShowMessage("Teh C Peng unlocked!");
    }

    public void BuyStoveUpgrade()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        if (finance.stoveUpgraded)
        {
            ShowMessage("Stove already upgraded!");
            return;
        }

        if (finance.balance < finance.stoveUpgradeCost)
        {
            ShowMessage("Not enough money!");
            return;
        }

        finance.UpgradeStove();
        ShowMessage("Stove upgraded!");
    }

    public void BuyKekLapis()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        if (finance.kekLapisUnlocked)
        {
            ShowMessage("Kek Lapis already unlocked!");
            return;
        }

        if (finance.balance < finance.kekLapisUnlockCost)
        {
            ShowMessage("Not enough money!");
            return;
        }

        finance.UnlockKekLapis();
        ShowMessage("Kek Lapis unlocked!");
    }

    public void BuyIngredients()
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
            return;

        if (finance.BuyIngredients(15f))
            ShowMessage("Ingredients purchased!");
        else
            ShowMessage("Unable to purchase ingredients!");
    }

    private void ShowMessage(string message)
    {
        if (statusText != null)
            statusText.text = message;

        Debug.Log(message);
    }
}