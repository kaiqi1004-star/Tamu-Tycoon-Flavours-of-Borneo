using UnityEngine;

public class CustomerUIFollow : MonoBehaviour
{
    public Transform customer;
    public Vector3 offset = new Vector3(0, 1.5f, 0);

    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Camera mainCamera;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = transform.parent as RectTransform;
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        mainCamera = Camera.main;

        HideSlider();
    }

    void LateUpdate()
    {
        if (customer == null || mainCamera == null ||
            parentRect == null || canvas == null)
            return;

        Vector3 screenPosition =
            mainCamera.WorldToScreenPoint(customer.position + offset);

        if (screenPosition.z < 0)
            return;

        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : canvas.worldCamera;

        Vector2 localPosition;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            screenPosition,
            uiCamera,
            out localPosition))
        {
            rectTransform.anchoredPosition = localPosition;
        }
    }

    public void ShowSlider()
    {
        canvasGroup.alpha = 1f;
    }

    public void HideSlider()
    {
        canvasGroup.alpha = 0f;
    }
}
