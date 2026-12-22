using UnityEngine;
using UnityEngine.UI;

public class CustomerSatisfaction : MonoBehaviour
{
    public float waitingTime = 30f;

    private Slider slider;
    private Image fillImage;
    private CustomerUIFollow uiFollow;
    private CustomerMovement customerMovement;

    private float remainingTime;
    private bool isWaiting = false;

    void Start()
    {
        slider = GetComponent<Slider>();
        fillImage = slider.fillRect.GetComponent<Image>();
        uiFollow = GetComponent<CustomerUIFollow>();

        slider.value = 100;

        if (uiFollow != null)
            uiFollow.HideSlider();
    }

    public void StartWaiting(CustomerMovement customer)
    {
        if (isWaiting)
            return;

        customerMovement = customer;
        remainingTime = waitingTime;
        isWaiting = true;

        slider.value = 100;

        if (uiFollow != null)
            uiFollow.ShowSlider();
    }

    void Update()
    {
        if (!isWaiting)
            return;

        remainingTime -= Time.deltaTime;

        slider.value = Mathf.Clamp(
            (remainingTime / waitingTime) * 100f,
            0f,
            100f
        );

        UpdateSliderColor();

        if (remainingTime <= 0)
        {
            isWaiting = false;

            if (uiFollow != null)
                uiFollow.HideSlider();

            if (customerMovement != null)
                customerMovement.LeaveAfterTimeout();
        }
    }

    void UpdateSliderColor()
    {
        if (slider.value > 60)
            fillImage.color = Color.green;
        else if (slider.value > 30)
            fillImage.color = Color.yellow;
        else
            fillImage.color = Color.red;
    }
}
