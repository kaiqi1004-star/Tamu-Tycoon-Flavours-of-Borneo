using UnityEngine;
using UnityEngine.SceneManagement;

public class FoodCollectionNavigation : MonoBehaviour
{
    public void BackToFoodStall()
    {
        SceneManager.LoadScene("FoodStallScene");
    }
}