using UnityEngine;
using TMPro;

public class FinanceUI : MonoBehaviour
{
    public TMP_Text balanceText;

    private void Update()
    {
        if (FinanceManager.Instance == null)
            return;

        if (balanceText != null)
        {
            balanceText.text =
                "BALANCE: RM" +
                FinanceManager.Instance.balance.ToString("F2");
        }
    }
}