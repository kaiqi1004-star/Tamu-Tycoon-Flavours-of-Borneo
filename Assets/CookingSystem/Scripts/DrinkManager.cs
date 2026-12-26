
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DrinkManager : MonoBehaviour
{
    public TMP_Text drinkStatusText;

    public Button drinkSlot1;
    public Button drinkSlot2;

    public GameObject drinkIndicator;
    public Slider drinkProgressBar;

    public Sprite completedDrinkSprite;
    [Header("Unlock UI")]
    public GameObject drinksButton;
    public GameObject drinkQueue;

    private bool isPreparing = false;

    private Button latestPreparedDrink;

    public bool HasPreparedDrink
    {
        get
        {
            return (drinkSlot1.gameObject.activeSelf ||
                    drinkSlot2.gameObject.activeSelf);
        }
    }

    private void Start()
    {
        drinkSlot1.gameObject.SetActive(false);
        drinkSlot2.gameObject.SetActive(false);

        drinkIndicator.SetActive(false);
        drinkProgressBar.value = 0f;

        FinanceManager finance = FinanceManager.Instance;

        bool isUnlocked = finance != null &&
                          finance.currentDay >= 2 &&
                          finance.tehCPengUnlocked;

        drinksButton.SetActive(isUnlocked);
        drinkQueue.SetActive(isUnlocked);
        drinkStatusText.gameObject.SetActive(isUnlocked);
    }

    public void StartPreparingDrink()
    {

        FinanceManager finance = FinanceManager.Instance;

        if (finance == null || !finance.tehCPengUnlocked)
        {
            drinkStatusText.text = "Teh C Peng is locked!";
            return;
        }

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

        drinkIndicator.SetActive(true);
        drinkProgressBar.value = 0f;

        float preparationTime = 3f;
        float elapsedTime = 0f;

        while (elapsedTime < preparationTime)
        {
            drinkStatusText.text =
                "Preparing drink...\n" +
                Mathf.Ceil(preparationTime - elapsedTime) + "s";

            elapsedTime += Time.deltaTime;

            drinkProgressBar.value = elapsedTime / preparationTime;

            yield return null;
        }

        drinkProgressBar.value = 1f;

        Image drinkImage = slot.GetComponent<Image>();

        drinkImage.sprite = completedDrinkSprite;
        drinkImage.color = Color.white;

        slot.gameObject.SetActive(true);

        latestPreparedDrink = slot;

        FindAnyObjectByType<TrashManager>().SelectDrink();

        drinkStatusText.text = "Drink is ready!";

        drinkIndicator.SetActive(false);
        drinkProgressBar.value = 0f;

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

    public bool TryServeDrink()
    {
        if (drinkSlot1.gameObject.activeSelf)
        {
            ServeDrink(drinkSlot1);
            return true;
        }

        if (drinkSlot2.gameObject.activeSelf)
        {
            ServeDrink(drinkSlot2);
            return true;
        }

        return false;
    }

    private void ServeDrink(Button slot)
    {
        if (!slot.gameObject.activeSelf)
            return;

        slot.gameObject.SetActive(false);

        drinkStatusText.text = "Drink served!";
    }

    public void DiscardDrink()
    {
        if (latestPreparedDrink != null &&
            latestPreparedDrink.gameObject.activeSelf)
        {
            latestPreparedDrink.gameObject.SetActive(false);
            latestPreparedDrink = null;

            drinkStatusText.text = "Drink discarded!";
        }
        else
        {
            drinkStatusText.text = "No prepared drink to discard!";
        }
    }
}
