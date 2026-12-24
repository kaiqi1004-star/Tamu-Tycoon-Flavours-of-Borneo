using UnityEngine;
using System.Collections.Generic;

public class RandomOrderGenerator : MonoBehaviour
{
    [Header("Available Food")]
    public List<string> foodMenu = new List<string>()
    {
        "Laksa Sarawak",
        "Kolo Mee",
        "Nasi Ayam",
        "Mee Kolok",
        "Teh C Peng",
        "ABC"
    };

    public string GenerateOrder()
    {
        if (foodMenu.Count == 0)
            return "No food available";

        int randomIndex = Random.Range(0, foodMenu.Count);

        string selectedFood = foodMenu[randomIndex];

        Debug.Log("Customer ordered: " + selectedFood);

        return selectedFood;
    }
}
