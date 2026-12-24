
using UnityEngine;
using UnityEngine.InputSystem;

public class CookingIntegrationTest : MonoBehaviour
{
    public CookingManager cookingManager;
    public DrinkManager drinkManager;
    public CakeManager cakeManager;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            Debug.Log("Laksa ready: " + cookingManager.IsLaksaReady);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            Debug.Log("Drink ready: " + drinkManager.HasPreparedDrink);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            Debug.Log("Cake ready: " + cakeManager.IsCakeReady);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            Debug.Log("Laksa served: " + cookingManager.TryServeLaksa());

        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            Debug.Log("Drink served: " + drinkManager.TryServeDrink());

        if (Keyboard.current.digit6Key.wasPressedThisFrame)
            Debug.Log("Cake served: " + cakeManager.TryServeCake());
    }
}
