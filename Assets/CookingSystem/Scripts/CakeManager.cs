
using UnityEngine;

public class CakeManager : MonoBehaviour
{
    public GameObject cakeSlice;

    public void PrepareCake()
    {
        FindAnyObjectByType<TrashManager>().SelectCake();

        if (cakeSlice.activeSelf)
            return;

        cakeSlice.SetActive(true);
    }

    public void ServeCake()
    {
        if (!cakeSlice.activeSelf)
            return;

        cakeSlice.SetActive(false);
    }

    public void DiscardCake()
    {
        if (!cakeSlice.activeSelf)
            return;

        cakeSlice.SetActive(false);
        Debug.Log("Kek Lapis discarded!");
    }
}
