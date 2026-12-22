using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Customer Characters")]
    public CustomerMovement[] customers;

    [Header("Order Manager")]
    public CustomerOrder orderManager;

    [Header("Settings")]
    public float spawnInterval = 2f;
    public int maxActiveCustomers = 2;

    private List<CustomerMovement> availableCustomers =
        new List<CustomerMovement>();

    private int activeCustomers = 0;
    private bool isDayRunning = false;

    void Start()
    {
        foreach (CustomerMovement customer in customers)
        {
            if (customer != null)
            {
                customer.gameObject.SetActive(false);
                availableCustomers.Add(customer);
            }
        }
        if (orderManager != null)
        {
            orderManager.SetupDay(
                orderManager.foodMenuManager.currentDay
            );

            StartDay();
        }
    }

    public void StartDay()
    {
        if (orderManager == null)
        {
            Debug.LogError("CustomerOrder is not assigned!");
            return;
        }

        isDayRunning = true;
        StartCoroutine(SpawnInitialCustomers());
    }

    IEnumerator SpawnInitialCustomers()
    {
        SpawnCustomer();

        yield return new WaitForSeconds(spawnInterval);

        SpawnCustomer();
    }

    void SpawnCustomer()
    {
        if (!isDayRunning)
            return;

        if (activeCustomers >= maxActiveCustomers)
            return;

        if (availableCustomers.Count == 0)
            return;

        OrderData order = orderManager.GetNextOrder();

        if (order == null)
        {
            Debug.Log("All daily orders have been assigned.");
            return;
        }

        int randomIndex = Random.Range(
            0, availableCustomers.Count
        );

        CustomerMovement customer =
            availableCustomers[randomIndex];

        availableCustomers.RemoveAt(randomIndex);

        activeCustomers++;

        customer.gameObject.SetActive(true);
        customer.StartCustomer(order, this);
    }

    public void CustomerFinished(CustomerMovement customer)
    {
        if (customer == null)
            return;

        customer.gameObject.SetActive(false);

        availableCustomers.Add(customer);
        activeCustomers--;

        if (orderManager.RemainingOrders > 0)
        {
            Invoke(nameof(SpawnCustomer), spawnInterval);
        }
        else if (activeCustomers == 0)
        {
            isDayRunning = false;
            Debug.Log("All customers have finished for today!");
        }
    }
}
