using UnityEngine;
using UnityEngine.SceneManagement;

public class CookingSceneNavigation : MonoBehaviour
{
    public void GoToShop()
    {
        SceneManager.LoadScene("ShopScene");
    }
}