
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
    public bool autoStartDay = true;
    [Header("Cooking Tutorial")]
    public CookingTutorialManager cookingTutorialManager;

    private bool wasTutorialActive = false;

    private bool IsTutorialActive =>
        cookingTutorialManager != null &&
        cookingTutorialManager.IsCookingTutorialActive;

    private int CurrentCustomerLimit =>
        IsTutorialActive ? 1 : maxActiveCustomers;

    private List<CustomerMovement> availableCustomers =
        new List<CustomerMovement>();

    private int activeCustomers = 0;
    private bool isDayRunning = false;
    public bool AllCustomersFinished =>
    orderManager != null &&
    orderManager.TotalOrders > 0 &&
    orderManager.RemainingOrders == 0 &&
    activeCustomers == 0 &&
    !isDayRunning;

    void Start()
    {
        if (cookingTutorialManager == null)
        {
            cookingTutorialManager =
                FindAnyObjectByType<CookingTutorialManager>();
        }

        foreach (CustomerMovement customer in customers)
        {
            if (customer != null)
            {
                customer.gameObject.SetActive(false);
                availableCustomers.Add(customer);
            }
        }

        if (autoStartDay && orderManager != null)
        {
            orderManager.SetupDay(
                orderManager.foodMenuManager.currentDay
            );

            StartDay();
        }
    }
    void Update()
    {
        bool tutorialActive = IsTutorialActive;

        if (wasTutorialActive &&
            !tutorialActive &&
            isDayRunning)
        {
            StartCoroutine(SpawnInitialCustomers());
        }

        wasTutorialActive = tutorialActive;
    }
    public void StartDay()
    {
        if (orderManager == null)
        {
            Debug.LogError("CustomerOrder is not assigned!");
            return;
        }

        if (isDayRunning)
            return;

        isDayRunning = true;
        StartCoroutine(SpawnInitialCustomers());
    }


    public void StopDay()
    {
        isDayRunning = false;

        StopAllCoroutines();
        CancelInvoke();

        availableCustomers.Clear();

        foreach (CustomerMovement customer in customers)
        {
            if (customer != null)
            {
                customer.ForceStopCustomer();
                availableCustomers.Add(customer);
            }
        }

        activeCustomers = 0;

        Debug.Log("Customer spawning stopped.");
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

        if (activeCustomers >= CurrentCustomerLimit)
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
        if (customer == null || !isDayRunning)
            return;

        if (availableCustomers.Contains(customer))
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
    public int TotalCustomers
    {
        get
        {
            return orderManager != null
                ? orderManager.TotalOrders
                : 0;
        }
    }

    public int FinishedCustomers
    {
        get
        {
            if (orderManager == null)
                return 0;

            return Mathf.Clamp(
                orderManager.TotalOrders
                - orderManager.RemainingOrders
                - activeCustomers,
                0,
                orderManager.TotalOrders
            );
        }
    }
}
