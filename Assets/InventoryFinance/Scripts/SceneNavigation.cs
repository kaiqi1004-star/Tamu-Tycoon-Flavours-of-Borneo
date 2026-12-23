using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public void OpenShop()
    {
        SceneManager.LoadScene("ShopScene");
    }

    public void OpenFinanceTest()
    {
        SceneManager.LoadScene("FinanceTestScene");
    }

    public void OpenCooking()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            "CookingTestScene"
        );
    }
}