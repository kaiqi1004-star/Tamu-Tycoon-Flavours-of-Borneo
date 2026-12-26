
using UnityEngine;
using TMPro;

public class GameplayFlowManager : MonoBehaviour
{
    [Header("Progression System")]
    public DayManager DayManager;
    public BusinessTimer BusinessTimer;

    [Header("Customer System")]
    public CustomerSpawner CustomerSpawner;
    public CustomerOrder CustomerOrder;
    public FoodMenuManager FoodMenuManager;

    [Header("Notification System")]
    public NotificationManager NotificationManager;

    [Header("Cooking Tutorial System")]
    public CookingTutorialManager CookingTutorialManager;

    [Header("Daily Report System")]
    public DailyReportUI DailyReportUI;

    [Header("Customer Counter HUD")]
    public TMP_Text CustomerCountText;

    private bool businessStarted = false;
    private bool businessEnded = false;

    public void BeginBusiness()
    {
        if (businessStarted || businessEnded)
            return;

        FinanceManager finance = FinanceManager.Instance;

        if (finance == null)
        {
            Debug.LogError("FinanceManager is missing!");
            return;
        }

        if (DayManager == null ||
            BusinessTimer == null ||
            CustomerSpawner == null ||
            CustomerOrder == null ||
            FoodMenuManager == null ||
            NotificationManager == null)
        {
            Debug.LogError(
                "GameplayFlowManager references are missing!"
            );
            return;
        }

        DayManager.SyncDayFromFinance();

        int day = DayManager.CurrentDay;

        finance.currentDay = day;

        FoodMenuManager.SetDay(day);

        CustomerOrder.SetupDay(day);

        BusinessTimer.PrepareTimer();

        // Save starting financial state.
        finance.SaveDayStart();

        // Save starting ingredient stock.
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.SaveDayStart();
        }

        NotificationManager.CloseNotification();

        // Start cooking tutorial before spawning customers.
        if (day == 1 && CookingTutorialManager != null)
        {
            CookingTutorialManager.StartCookingTutorial();
        }

        BusinessTimer.StartBusiness();

        CustomerSpawner.StartDay();

        businessStarted = true;
        businessEnded = false;

        Debug.Log("Day " + day + " business started!");
    }

    private void Update()
    {
        UpdateCustomerCount();

        if (!businessStarted || businessEnded)
            return;

        if (Time.timeScale == 0f)
            return;

        if (!BusinessTimer.IsBusinessOpen ||
            CustomerSpawner.AllCustomersFinished)
        {
            FinishBusiness();
        }
    }
    private void UpdateCustomerCount()
    {
        if (CustomerCountText == null ||
            CustomerSpawner == null ||
            businessEnded)
            return;

        CustomerCountText.text =
            "Customers\n" +
            CustomerSpawner.FinishedCustomers +
            "/" +
            CustomerSpawner.TotalCustomers;
    }
    public void FinishBusiness()
    {
        if (!businessStarted || businessEnded)
            return;

        businessEnded = true;

        if (BusinessTimer.IsBusinessOpen)
        {
            BusinessTimer.EndBusiness();
        }

        CustomerSpawner.StopDay();

        FinanceManager finance = FinanceManager.Instance;

        if (DailyReportUI != null)
        {
            DailyReportUI.ShowReport();
        }
        else
        {
            if (finance != null)
            {
                finance.EndDay();
            }

            Debug.LogWarning("DailyReportUI is not assigned!");
        }

        Debug.Log("Business completed!");
    }
}
