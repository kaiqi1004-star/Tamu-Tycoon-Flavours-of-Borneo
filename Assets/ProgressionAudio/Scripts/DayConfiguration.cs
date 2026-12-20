
using UnityEngine;

public class DayConfiguration : MonoBehaviour
{
    public int[] CustomerCounts = { 8, 12, 15, 18 };
    public int[] ProfitTargets = { 30, 50, 70, 100 };
    public int[] ShopRents = { 10, 15, 20, 25 };
    public int[] IngredientCosts = { 20, 25, 30, 35 };

    public string[] NotificationTitles =
    {
        "Welcome to Your Stall!",
        "New Beverage Available!",
        "Equipment Upgrade Available!",
        "New Food and Special Event!"
    };

    [TextArea(2, 4)]
    public string[] NotificationMessages =
    {
        "Start your business by preparing and serving Laksa Sarawak.",

        "Teh C Peng Special is now available for purchase in the store.",

        "Upgrade your stove to reduce cooking time from 10 to 7 seconds.",

        "Kek Lapis is now available for purchase. Look out for a special customer!"
    };
}
