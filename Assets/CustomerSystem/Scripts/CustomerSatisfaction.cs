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

    [Header("Cooking Tutorial")]
    public CookingTutorialManager cookingTutorialManager;
    // NEW: Customer Face
    public Image faceImage;
    public Sprite happyFace;
    public Sprite neutralFace;
    public Sprite angryFace;

    private Slider slider;
    private Image fillImage;
    private CustomerMovement customerMovement;

    private float remainingTime;
    private float satisfaction;

    private bool isWaiting = false;

    public float CurrentSatisfaction => satisfaction;

    void Start()
    {
        if (cookingTutorialManager == null)
        {
            cookingTutorialManager =
                FindAnyObjectByType<CookingTutorialManager>();
        }

        slider = GetComponent<Slider>();

        if (slider != null)
        {
            fillImage = slider.fillRect.GetComponent<Image>();
            slider.minValue = 0;
            slider.maxValue = 100;
        }

        ResetSatisfaction();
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

        UpdateSlider();
        ShowCustomerUI();

        Debug.Log("Customer started waiting.");
    }

    void Update()
    {
        if (!isWaiting)
            return;

        // Pause customer patience during cooking tutorial.
        if (cookingTutorialManager != null &&
            cookingTutorialManager.IsCookingTutorialActive)
        {
            return;
        }

        remainingTime -= Time.deltaTime;

        float decreaseRate = initialSatisfaction / waitingTime;

        satisfaction -= decreaseRate * Time.deltaTime;

        satisfaction = Mathf.Clamp(satisfaction, 0f, 100f);

        UpdateSlider();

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
    }

    public void ApplyIncorrectOrder()
    {
        satisfaction = Mathf.Clamp(
            satisfaction - incorrectOrderPenalty,
            0f,
            100f
        );

        UpdateSlider();
    }

    public void CompleteWaiting()
    {
        if (!isWaiting)
            return;

        isWaiting = false;

        HideCustomerUI();

        Debug.Log("Customer order completed.");

        if (customerMovement != null)
            customerMovement.LeaveAfterOrderComplete();
    }

    public void ResetSatisfaction()
    {
        isWaiting = false;
        remainingTime = waitingTime;
        satisfaction = initialSatisfaction;

        UpdateSlider();
    }

    public void StopWaiting()
    {
        ResetSatisfaction();

        HideCustomerUI();

        customerMovement = null;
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

        // Change slider colour
        if (fillImage != null)
        {
            if (satisfaction > 60)
                fillImage.color = Color.green;
            else if (satisfaction > 30)
                fillImage.color = Color.yellow;
            else
                fillImage.color = Color.red;
        }

        // Change customer face
        if (faceImage != null)
        {
            if (satisfaction >= 60)
                faceImage.sprite = happyFace;
            else if (satisfaction >= 30)
                faceImage.sprite = neutralFace;
            else
                faceImage.sprite = angryFace;
        }
    }
}