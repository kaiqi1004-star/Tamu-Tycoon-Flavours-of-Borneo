
using UnityEngine;

public class DayConfiguration : MonoBehaviour
{
    public int[] CustomerCounts = { 6, 8, 10, 12 };

    public int[] RevenueTargets = { 40, 70, 100, 200 };

    public int[] ShopRents = { 50, 50, 50, 50 };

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
