
using UnityEngine;

public class CustomerFoodService : MonoBehaviour
{
    [Header("Cooking Systems")]
    public CookingManager cookingManager;
    public DrinkManager drinkManager;
    public CakeManager cakeManager;

    [Header("Payment")]
    public CustomerPaymentBridge paymentBridge;

    [Header("Customer")]
    public CustomerMovement currentCustomer;

    private OrderData currentOrder;

    private int laksaServed;
    private int drinkServed;
    private int cakeServed;

    public void SetCustomer(CustomerMovement customer)
    {
        currentCustomer = customer;
        currentOrder = customer != null ? customer.CurrentOrder : null;

        laksaServed = 0;
        drinkServed = 0;
        cakeServed = 0;
    }

    public void ServeLaksa()
    {
        if (!CanServe("Laksa Sarawak", laksaServed))
            return;

        if (cookingManager != null && cookingManager.TryServeLaksa())
        {
            laksaServed++;
            CheckOrderComplete();
        }
    }

    public void ServeDrink()
    {
        if (!CanServe("Teh C Peng Special", drinkServed))
            return;

        if (drinkManager != null && drinkManager.TryServeDrink())
        {
            drinkServed++;
            CheckOrderComplete();
        }
    }

    public void ServeCake()
    {
        if (!CanServe("Kek Lapis", cakeServed))
            return;

        if (cakeManager != null && cakeManager.TryServeCake())
        {
            cakeServed++;
            CheckOrderComplete();
        }
    }

    private bool CanServe(string food, int alreadyServed)
    {
        if (currentCustomer == null || currentOrder == null)
        {
            Debug.Log("No customer is waiting.");
            return false;
        }

        int required = 0;

        foreach (string item in currentOrder.foodItems)
        {
            if (item == food)
                required++;
        }

        if (alreadyServed >= required)
        {
            Debug.Log("Customer did not order more " + food + ".");
            return false;
        }

        return true;
    }

    private void CheckOrderComplete()
    {
        if (currentOrder == null || currentCustomer == null)
            return;

        int requiredLaksa = 0;
        int requiredDrinks = 0;
        int requiredCake = 0;

        foreach (string item in currentOrder.foodItems)
        {
            if (item == "Laksa Sarawak") requiredLaksa++;
            if (item == "Teh C Peng Special") requiredDrinks++;
            if (item == "Kek Lapis") requiredCake++;
        }

        if (laksaServed >= requiredLaksa &&
            drinkServed >= requiredDrinks &&
            cakeServed >= requiredCake)
        {
            // Record the completed order payment.
            if (paymentBridge != null)
            {
                paymentBridge.RecordSuccessfulSale(
                    laksaServed,
                    drinkServed,
                    cakeServed,
                    currentOrder.tipAmount
                );
            }
            else
            {
                Debug.LogWarning("CustomerPaymentBridge is not assigned!");
            }

            // Tell the customer to leave.
            if (currentCustomer.satisfaction != null)
            {
                currentCustomer.satisfaction.CompleteWaiting();
            }
            else
            {
                currentCustomer.LeaveAfterOrderComplete();
            }

            currentCustomer = null;
            currentOrder = null;
        }
    }
}
