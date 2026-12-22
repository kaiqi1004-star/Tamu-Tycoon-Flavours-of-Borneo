using UnityEngine;
using TMPro;

public class OrderBubbleUI : MonoBehaviour
{
    [Header("Order Details")]
    public TMP_Text orderDetailsText;

    public void ShowOrder(OrderData order)
    {
        if (order == null || orderDetailsText == null)
            return;

        string description = order.GetOrderDescription();

        if (order.isSpecialCustomer)
        {
            description += "\nSPECIAL CUSTOMER!";
        }

        orderDetailsText.text = description;

        gameObject.SetActive(true);
    }

    public void HideOrder()
    {
        gameObject.SetActive(false);
    }
}
