using UnityEngine;

public class CustomerUIFollow : MonoBehaviour
{
    public Transform customer;
    public Vector3 offset = new Vector3(0, 1.5f, 0);

    private RectTransform rectTransform;
    private Camera mainCamera;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCamera = Camera.main;

        // Hide slider initially
        gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (customer == null || mainCamera == null)
            return;

        Vector3 screenPosition =
            mainCamera.WorldToScreenPoint(customer.position + offset);

        rectTransform.position = screenPosition;
    }

    public void ShowSlider()
    {
        gameObject.SetActive(true);
    }

    public void HideSlider()
    {
        gameObject.SetActive(false);
    }
}
