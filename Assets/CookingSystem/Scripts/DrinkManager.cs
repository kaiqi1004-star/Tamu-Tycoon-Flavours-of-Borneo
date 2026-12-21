
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DrinkManager : MonoBehaviour
{
    public TMP_Text drinkStatusText;

    public Button drinkSlot1;
    public Button drinkSlot2;

    public Sprite completedDrinkSprite;

    private bool isPreparing = false;

    private void Start()
    {
        drinkSlot1.gameObject.SetActive(false);
        drinkSlot2.gameObject.SetActive(false);
    }

    public void StartPreparingDrink()
    {
        if (isPreparing)
            return;

        Button availableSlot = null;

        if (!drinkSlot1.gameObject.activeSelf)
        {
            availableSlot = drinkSlot1;
        }
        else if (!drinkSlot2.gameObject.activeSelf)
        {
            availableSlot = drinkSlot2;
        }

        if (availableSlot == null)
        {
            drinkStatusText.text = "Both slots full!";
            return;
        }

        StartCoroutine(PrepareDrink(availableSlot));
    }

    private IEnumerator PrepareDrink(Button slot)
    {
        isPreparing = true;

        for (int seconds = 2; seconds > 0; seconds--)
        {
            drinkStatusText.text =
                "Preparing drink...\n" +
                seconds + "s";

            yield return new WaitForSeconds(1f);
        }

        Image drinkImage = slot.GetComponent<Image>();

        drinkImage.sprite = completedDrinkSprite;
        drinkImage.color = Color.white;

        slot.gameObject.SetActive(true);

        drinkStatusText.text = "Drink is ready!";

        isPreparing = false;
    }

    public void ServeDrink1()
    {
        ServeDrink(drinkSlot1);
    }

    public void ServeDrink2()
    {
        ServeDrink(drinkSlot2);
    }

    private void ServeDrink(Button slot)
    {
        if (!slot.gameObject.activeSelf)
            return;

        slot.gameObject.SetActive(false);

        drinkStatusText.text = "Drink served!";
    }
}
