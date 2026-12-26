
using UnityEngine;
using System.Collections.Generic;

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
  
    [Header("Cooking Tutorial")]
    public CookingTutorialManager cookingTutorialManager;
    private class ServingRecord
    {
        public OrderData order;
        public int laksaServed;
        public int drinkServed;
        public int cakeServed;
    }

    private Dictionary<CustomerMovement, ServingRecord>
        customerRecords = new Dictionary<CustomerMovement, ServingRecord>();

    public void SetCustomer(CustomerMovement customer)
    {
        if (customer == null ||
            !customer.IsWaitingForFood ||
            customer.CurrentOrder == null)
            return;

        // Remove previous customer highlight
        if (currentCustomer != null &&
            currentCustomer.bubbleFollow != null)
        {
            currentCustomer.bubbleFollow.SetSelected(false);
        }

        // Select new customer
        currentCustomer = customer;

        if (currentCustomer.bubbleFollow != null)
        {
            currentCustomer.bubbleFollow.SetSelected(true);
        }

        if (!customerRecords.ContainsKey(customer) ||
            customerRecords[customer].order != customer.CurrentOrder)
        {
            customerRecords[customer] = new ServingRecord
            {
                order = customer.CurrentOrder
            };
        }

        Debug.Log("Selected customer: " + customer.name);
    }

    private ServingRecord GetRecord()
    {
        if (currentCustomer == null ||
            !currentCustomer.IsWaitingForFood)
        {
            Debug.Log("Please select a waiting customer.");
            return null;
        }

        if (!customerRecords.TryGetValue(
            currentCustomer, out ServingRecord record))
            return null;

        if (record.order != currentCustomer.CurrentOrder)
            return null;

        return record;
    }

    public void ServeLaksa()
    {
        ServingRecord record = GetRecord();

        if (record == null ||
            !CanServe(record, "Laksa Sarawak", record.laksaServed))
            return;

        if (cookingManager != null &&
            cookingManager.TryServeLaksa())
        {
            record.laksaServed++;
            UpdateRemainingOrder(record);
            CheckOrderComplete(record);

            // Complete the cooking tutorial after successful serving.
            if (cookingTutorialManager != null)
            {
                cookingTutorialManager.PerformAction("Serve");
            }
        }
    }

    public void ServeDrink()
    {
        ServingRecord record = GetRecord();

        if (record == null ||
            !CanServe(record, "Teh C Peng Special", record.drinkServed))
            return;

        if (drinkManager != null &&
            drinkManager.TryServeDrink())
        {
            record.drinkServed++;
            UpdateRemainingOrder(record);
            CheckOrderComplete(record);
        }
    }

    public void ServeCake()
    {
        ServingRecord record = GetRecord();

        if (record == null ||
            !CanServe(record, "Kek Lapis", record.cakeServed))
            return;

        if (cakeManager != null &&
            cakeManager.TryServeCake())
        {
            record.cakeServed++;
            UpdateRemainingOrder(record);
            CheckOrderComplete(record);
        }
    }

    private int CountRequired(OrderData order, string food)
    {
        int required = 0;

        foreach (string item in order.foodItems)
        {
            if (item == food)
                required++;
        }

        return required;
    }

    private bool CanServe(
        ServingRecord record, string food, int alreadyServed)
    {
        if (alreadyServed >= CountRequired(record.order, food))
        {
            Debug.Log("Customer did not order more " + food);
            return false;
        }

        return true;
    }
    private void UpdateRemainingOrder(ServingRecord record)
    {
        if (currentCustomer == null ||
            currentCustomer.bubbleFollow == null)
            return;

        int laksaRemaining =
            CountRequired(record.order, "Laksa Sarawak")
            - record.laksaServed;

        int tehRemaining =
            CountRequired(record.order, "Teh C Peng Special")
            - record.drinkServed;

        int kekRemaining =
            CountRequired(record.order, "Kek Lapis")
            - record.cakeServed;

        currentCustomer.bubbleFollow.UpdateFoodItems(
            laksaRemaining,
            tehRemaining,
            kekRemaining
        );
    }
    private void CheckOrderComplete(ServingRecord record)
    {
        if (currentCustomer == null)
            return;

        if (record.laksaServed >=
            CountRequired(record.order, "Laksa Sarawak") &&
            record.drinkServed >=
            CountRequired(record.order, "Teh C Peng Special") &&
            record.cakeServed >=
            CountRequired(record.order, "Kek Lapis"))
        {
            if (paymentBridge != null)
            {
                paymentBridge.RecordSuccessfulSale(
                    record.laksaServed,
                    record.drinkServed,
                    record.cakeServed,
                    record.order.tipAmount
                );
            }
            else
            {
                Debug.LogWarning(
                    "CustomerPaymentBridge is not assigned!");
            }

            CustomerMovement completedCustomer = currentCustomer;

            if (completedCustomer.bubbleFollow != null)
            {
                completedCustomer.bubbleFollow.SetSelected(false);
            }

            customerRecords.Remove(completedCustomer);
            currentCustomer = null;

            if (completedCustomer.satisfaction != null)
            {
                completedCustomer.satisfaction.CompleteWaiting();
            }
            else
            {
                completedCustomer.LeaveAfterOrderComplete();
            }

            Debug.Log("Customer order completed!");
        }
    }
    private void Update()
    {
        if (currentCustomer != null &&
            !currentCustomer.IsWaitingForFood)
        {
            if (currentCustomer.bubbleFollow != null)
            {
                currentCustomer.bubbleFollow.SetSelected(false);
            }

            customerRecords.Remove(currentCustomer);
            currentCustomer = null;
        }
    }
}
