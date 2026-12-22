using UnityEngine;
using UnityEngine.UI;

public class CustomerSatisfaction : MonoBehaviour
{
    [Header("Customer Settings")]
    public float waitingTime = 45f;
    public float initialSatisfaction = 100f;

    [Header("Satisfaction Settings")]
    public float correctOrderReward = 5f;
    public float incorrectOrderPenalty = 10f;

    [Header("Customer UI")]
    public CustomerUIFollow uiFollow;
    public CustomerUIFollow bubbleFollow;
    public RandomOrderGenerator orderGenerator;

    private Slider slider;
    private Image fillImage;
    private CustomerMovement customerMovement;

    private float remainingTime;
    private float satisfaction;

    private bool isWaiting = false;

    public float CurrentSatisfaction => satisfaction;

    void Start()
    {
        slider = GetComponent<Slider>();

        if (slider != null)
        {
            fillImage = slider.fillRect.GetComponent<Image>();

            slider.minValue = 0;
            slider.maxValue = 100;
            slider.value = initialSatisfaction;
        }

        satisfaction = initialSatisfaction;

        // Hide both UI elements at the beginning
        HideCustomerUI();
    }

    public void StartWaiting(CustomerMovement customer)
    {
        if (isWaiting)
            return;

        customerMovement = customer;
        remainingTime = waitingTime;
        satisfaction = initialSatisfaction;
        isWaiting = true;

        // Generate random customer order
        if (orderGenerator != null && bubbleFollow != null)
        {
            string order = orderGenerator.GenerateOrder();

            bubbleFollow.SetOrderDetails(
                "1x " + order
            );
        }

        UpdateSlider();

        // Show both UI
        if (uiFollow != null)
            uiFollow.ShowSlider();

        if (bubbleFollow != null)
            bubbleFollow.ShowSlider();

        Debug.Log("Customer order generated!");
    }

    void Update()
    {
        if (!isWaiting)
            return;

        remainingTime -= Time.deltaTime;

        // Gradually decrease satisfaction
        float decreaseRate = initialSatisfaction / waitingTime;

        satisfaction -= decreaseRate * Time.deltaTime;

        satisfaction = Mathf.Clamp(
            satisfaction,
            0f,
            100f
        );

        UpdateSlider();

        // Customer leaves when patience runs out
        if (remainingTime <= 0)
        {
            isWaiting = false;
            satisfaction = 0;

            UpdateSlider();

            HideCustomerUI();

            Debug.Log("Customer patience expired. Order cancelled.");

            if (customerMovement != null)
                customerMovement.LeaveAfterTimeout();
        }
    }

    public void ApplyCorrectOrder()
    {
        satisfaction = Mathf.Clamp(
            satisfaction + correctOrderReward,
            0f,
            100f
        );

        UpdateSlider();

        Debug.Log("Correct order! Satisfaction increased.");
    }

    public void ApplyIncorrectOrder()
    {
        satisfaction = Mathf.Clamp(
            satisfaction - incorrectOrderPenalty,
            0f,
            100f
        );

        UpdateSlider();

        Debug.Log("Incorrect order! Satisfaction decreased.");
    }

    public void CompleteWaiting()
    {
        if (!isWaiting)
            return;

        isWaiting = false;

        HideCustomerUI();

        Debug.Log("Customer order completed.");
    }

    void ShowCustomerUI()
    {
        if (uiFollow != null)
            uiFollow.ShowSlider();

        if (bubbleFollow != null)
            bubbleFollow.ShowSlider();
    }

    void HideCustomerUI()
    {
        if (uiFollow != null)
            uiFollow.HideSlider();

        if (bubbleFollow != null)
            bubbleFollow.HideSlider();
    }

    void UpdateSlider()
    {
        if (slider == null)
            return;

        slider.value = satisfaction;

        if (fillImage == null)
            return;

        if (satisfaction > 60)
            fillImage.color = Color.green;
        else if (satisfaction > 30)
            fillImage.color = Color.yellow;
        else
            fillImage.color = Color.red;
    }
}
