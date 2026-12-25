using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class OrderData
{
    public List<string> foodItems = new List<string>();

    public bool isSpecialCustomer;
    public int tipAmount;

    public string GetOrderDescription()
    {
        Dictionary<string, int> foodCounts = new Dictionary<string, int>();

        foreach (string food in foodItems)
        {
            if (foodCounts.ContainsKey(food))
                foodCounts[food]++;
            else
                foodCounts.Add(food, 1);
        }

        List<string> descriptions = new List<string>();

        foreach (var item in foodCounts)
        {
            descriptions.Add(item.Value + " " + item.Key);
        }

        return string.Join(" + ", descriptions);
    }
}

public class CustomerOrder : MonoBehaviour
{
    public FoodMenuManager foodMenuManager;
    public List<OrderData> dailyOrders = new List<OrderData>();

    private List<OrderData> remainingOrders = new List<OrderData>();

    public int TotalOrders
    {
        get { return dailyOrders.Count; }
    }

    public int RemainingOrders
    {
        get { return remainingOrders.Count; }
    }

    public void SetupDay(int day)
    {
        if (foodMenuManager != null)
        {
            foodMenuManager.SetDay(day);
        }

        dailyOrders.Clear();

        if (day == 1)
        {
            AddOrder("Laksa Sarawak");
            AddOrder("Laksa Sarawak");
            AddOrder("Laksa Sarawak");
            AddOrder("Laksa Sarawak");
            AddOrder("Laksa Sarawak");
            AddOrder("Laksa Sarawak");
        }

        else if (day == 2)
        {
            AddOrder("Laksa Sarawak", "Laksa Sarawak");
            AddOrder("Teh C Peng Special");

            for (int i = 0; i < 6; i++)
                AddOrder("Laksa Sarawak", "Teh C Peng Special");
        }

        else if (day == 3)
        {
            for (int i = 0; i < 2; i++)
                AddOrder("Laksa Sarawak", "Laksa Sarawak");

            for (int i = 0; i < 2; i++)
                AddOrder("Laksa Sarawak", "Laksa Sarawak",
                         "Teh C Peng Special");

            for (int i = 0; i < 2; i++)
                AddOrder("Teh C Peng Special");

            for (int i = 0; i < 4; i++)
                AddOrder("Laksa Sarawak", "Teh C Peng Special");
        }

        else if (day == 4)
        {
            for (int i = 0; i < 2; i++)
                AddOrder("Laksa Sarawak", "Laksa Sarawak");

            AddSpecialOrder("Kek Lapis", "Kek Lapis", 100);

            for (int i = 0; i < 3; i++)
                AddOrder("Laksa Sarawak", "Teh C Peng Special");

            AddOrder("Teh C Peng Special", "Kek Lapis", "Kek Lapis");

            for (int i = 0; i < 5; i++)
                AddOrder("Laksa Sarawak", "Teh C Peng Special",
                         "Kek Lapis");
        }

        ShuffleOrders();

        remainingOrders = new List<OrderData>(dailyOrders);

        Debug.Log("Day " + day + ": " + dailyOrders.Count +
                  " customer orders prepared.");
    }
    void Start()
    {
        if (foodMenuManager != null)
        {
            SetupDay(foodMenuManager.currentDay);
        }
        else
        {
            Debug.LogError("FoodMenuManager is not assigned!");
        }
    }

    void AddOrder(params string[] foods)
    {
        OrderData order = new OrderData();

        foreach (string food in foods)
        {
            if (foodMenuManager != null &&
                foodMenuManager.IsFoodAvailable(food))
            {
                order.foodItems.Add(food);
            }
            else
            {
                order.foodItems.Add("Laksa Sarawak");
            }
        }

        dailyOrders.Add(order);
    }

    void AddSpecialOrder(params object[] data)
    {
        string firstFood = data[0].ToString();
        string secondFood = data[1].ToString();

        if (foodMenuManager == null ||
            !foodMenuManager.IsFoodAvailable(firstFood) ||
            !foodMenuManager.IsFoodAvailable(secondFood))
        {
            AddOrder(firstFood, secondFood);
            return;
        }

        OrderData order = new OrderData();

        order.foodItems.Add(firstFood);
        order.foodItems.Add(secondFood);

        order.isSpecialCustomer = true;
        order.tipAmount = (int)data[2];

        dailyOrders.Add(order);
    }

    void ShuffleOrders()
    {
        for (int i = 0; i < dailyOrders.Count; i++)
        {
            int randomIndex = Random.Range(i, dailyOrders.Count);

            OrderData temp = dailyOrders[i];
            dailyOrders[i] = dailyOrders[randomIndex];
            dailyOrders[randomIndex] = temp;
        }
    }

    public OrderData GetNextOrder()
    {
        if (remainingOrders.Count == 0)
            return null;

        OrderData nextOrder = remainingOrders[0];
        remainingOrders.RemoveAt(0);

        return nextOrder;
    }
}
