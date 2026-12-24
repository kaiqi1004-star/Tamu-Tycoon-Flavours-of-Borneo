using UnityEngine;

public class CustomerPaymentBridge : MonoBehaviour
{
    public void RecordSuccessfulSale(
        int laksaCount,
        int tehCount,
        int cakeCount,
        float tipAmount)
    {
        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
        {
            Debug.LogWarning("FinanceManager missing!");
            return;
        }

        if (laksaCount < 0 || tehCount < 0 ||
            cakeCount < 0 || tipAmount < 0)
        {
            Debug.LogWarning("Invalid sale values!");
            return;
        }

        float revenue =
            laksaCount * finance.laksaPrice +
            tehCount * finance.tehCPengPrice +
            cakeCount * finance.kekLapisPrice;

        if (revenue <= 0)
            return;

        finance.AddRevenue(revenue);

        if (tipAmount > 0)
            finance.AddTips(tipAmount);

        Debug.Log("Customer payment recorded: RM" + revenue);
    }
}
