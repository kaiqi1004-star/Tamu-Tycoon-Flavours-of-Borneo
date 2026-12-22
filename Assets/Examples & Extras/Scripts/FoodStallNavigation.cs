using UnityEngine;
using UnityEngine.SceneManagement;

public class FoodStallNavigation : MonoBehaviour
{
    public void OpenGameplay()
    {
        SceneManager.LoadScene("GameplayScene");
    }

    public void OpenShop()
    {
        SceneManager.LoadScene("ShopScene");
    }

    public void OpenCollection()
    {
        SceneManager.LoadScene("FoodCollectionScene");
    }
}