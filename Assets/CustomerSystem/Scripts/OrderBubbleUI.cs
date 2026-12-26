
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class OrderBubbleUI : MonoBehaviour
{
    [Header("Order Details")]
    public TMP_Text orderDetailsText;

    [Header("Food Images")]
    public Image[] foodImages;

    [Header("Food Sprites")]
    public Sprite laksaSprite;
    public Sprite tehCPengSprite;
    public Sprite kekLapisSprite;
    public TMP_Text[] quantityTexts;


    public void ShowOrder(OrderData order)
    {
        if (order == null)
            return;

        if (orderDetailsText != null)
            orderDetailsText.gameObject.SetActive(false);

        // Hide all images and quantities
        for (int i = 0; i < foodImages.Length; i++)
        {
            if (foodImages[i] != null)
                foodImages[i].gameObject.SetActive(false);

            if (i < quantityTexts.Length && quantityTexts[i] != null)
                quantityTexts[i].gameObject.SetActive(false);
        }

        // Count repeated food
        Dictionary<string, int> foodCounts =
            new Dictionary<string, int>();

        foreach (string food in order.foodItems)
        {
            Debug.Log("Food: " + food);

            if (foodCounts.ContainsKey(food))
                foodCounts[food]++;
            else
                foodCounts.Add(food, 1);
        }


        // Display food images in fixed order
        string[] foodOrder =
        {
            "Laksa Sarawak",
            "Teh C Peng Special",
            "Kek Lapis"
        };

        int index = 0;

        foreach (string food in foodOrder)
        {
            if (!foodCounts.ContainsKey(food))
                continue;

            if (index >= foodImages.Length)
                break;

            Sprite foodSprite = GetFoodSprite(food);

            if (foodSprite != null && foodImages[index] != null)
            {
                foodImages[index].sprite = foodSprite;
                foodImages[index].gameObject.SetActive(true);

                if (index < quantityTexts.Length &&
                    quantityTexts[index] != null)
                {
                    quantityTexts[index].text =
                    "x" + foodCounts[food];

                    Debug.Log("Quantity displayed: " + food +
                              " x" + foodCounts[food]);

                    quantityTexts[index].color = Color.black;
                    quantityTexts[index].fontSize = 24;

                    quantityTexts[index].gameObject.SetActive(true);
                }
            }

            index++;
        }


        gameObject.SetActive(true);
    }


    Sprite GetFoodSprite(string foodName)
    {
        Debug.Log("Checking food sprite: " + foodName);

        switch (foodName)
        {
            case "Laksa Sarawak":
                return laksaSprite;

            case "Teh C Peng Special":
                return tehCPengSprite;

            case "Kek Lapis":
                return kekLapisSprite;

            default:
                return null;
        }
    }

    public void HideOrder()
    {
        gameObject.SetActive(false);
    }
}
