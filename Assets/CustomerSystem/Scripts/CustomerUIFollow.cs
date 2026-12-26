
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CustomerUIFollow : MonoBehaviour
{
    public Transform customer;
    public Vector3 offset = new Vector3(0, 1.5f, 0);

    private RectTransform rectTransform;
    private RectTransform parentRect;

    [Header("Order Details")]
    public TMP_Text orderText;
    [Header("Mystery Customer")]
    public TMP_Text orderTitle;

    private bool isSpecialCustomer = false;
    private bool isSelected = false;

    private Color normalTitleColor =
        new Color32(98, 76, 54, 255);

    private Color specialColor =
        new Color32(212, 160, 50, 255);

    private Color selectedColor =
        new Color32(57, 131, 77, 255);
    [Header("Food Items")]
    public GameObject laksaItem;
    public GameObject tehCPengItem;
    public GameObject kekLapisItem;

    [Header("Food Quantities")]
    public TMP_Text laksaQuantityText;
    public TMP_Text tehCPengQuantityText;
    public TMP_Text kekLapisQuantityText;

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
            mainCamera.WorldToScreenPoint(
                customer.position + offset);

        if (screenPosition.z < 0)
            return;

        Camera uiCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : canvas.worldCamera;

        Vector2 localPosition;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, screenPosition, uiCamera, out localPosition))
        {
            rectTransform.anchoredPosition = localPosition;
        }
    }

    public void ShowSlider()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;

            bool clickable = GetComponent<Button>() != null;

            canvasGroup.interactable = clickable;
            canvasGroup.blocksRaycasts = clickable;
        }
    }

    public void HideSlider()
    {
        SetSelected(false);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void SetOrderDetails(string order)
    {
        if (orderText != null)
            orderText.text = order;
    }
    public void UpdateFoodItems(
    int laksaCount,
    int tehCount,
    int kekCount)
    {
        UpdateFoodItem(
            laksaItem,
            laksaQuantityText,
            laksaCount);

        UpdateFoodItem(
            tehCPengItem,
            tehCPengQuantityText,
            tehCount);

        UpdateFoodItem(
            kekLapisItem,
            kekLapisQuantityText,
            kekCount);
    }

    private void UpdateFoodItem(
        GameObject foodItem,
        TMP_Text quantityText,
        int quantity)
    {
        if (foodItem != null)
            foodItem.SetActive(quantity > 0);

        if (quantityText != null)
            quantityText.text = "×" + quantity;
    }
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        UpdateOutline();
    }
    public void SetSpecialCustomer(bool special)
    {
        isSpecialCustomer = special;

        if (orderTitle != null)
        {
            orderTitle.text = special
                ? "MYSTERY CUSTOMER\nBONUS: RM100"
                : "ORDER";

            orderTitle.color = special
                ? new Color32(153, 101, 16, 255)
                : normalTitleColor;

            orderTitle.fontSize = special ? 20f : 30f;
        }

        UpdateOutline();
    }

    private void UpdateOutline()
    {
        Outline outline = GetComponent<Outline>();

        if (outline == null)
            return;

        outline.enabled =
            isSelected || isSpecialCustomer;

        outline.effectColor = isSelected
            ? selectedColor
            : specialColor;
    }
}
