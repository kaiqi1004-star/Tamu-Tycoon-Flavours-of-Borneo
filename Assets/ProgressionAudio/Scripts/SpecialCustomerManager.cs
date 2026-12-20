
using UnityEngine;

public class SpecialCustomerManager : MonoBehaviour
{
    public DayManager DayManager;
    public BusinessTimer BusinessTimer;

    public int RequiredDay = 4;
    public float TriggerTime = 60f;
    public int SpecialBonus = 100;

    public float ElapsedBusinessTime = 0f;

    public bool HasEventTriggered = false;
    public bool IsSpecialCustomerActive = false;
    public bool IsSpecialOrderCompleted = false;

    public int BonusEarned = 0;

    private void Update()
    {
        if (!BusinessTimer.IsBusinessOpen)
            return;

        if (DayManager.CurrentDay != RequiredDay)
            return;

        if (HasEventTriggered)
            return;

        ElapsedBusinessTime += Time.deltaTime;

        if (ElapsedBusinessTime >= TriggerTime)
        {
            TriggerSpecialCustomer();
        }
    }

    public void TriggerSpecialCustomer()
    {
        if (DayManager.CurrentDay != RequiredDay)
            return;

        if (!BusinessTimer.IsBusinessOpen)
            return;

        if (HasEventTriggered)
            return;

        HasEventTriggered = true;
        IsSpecialCustomerActive = true;

        Debug.Log("Mystery Customer Has Arrived!");
    }

    public void CompleteSpecialOrder()
    {
        if (!IsSpecialCustomerActive ||
            !BusinessTimer.IsBusinessOpen)
            return;

        IsSpecialCustomerActive = false;
        IsSpecialOrderCompleted = true;

        BonusEarned = SpecialBonus;

        Debug.Log("Special Bonus: RM" + BonusEarned);
    }

    public void FailSpecialOrder()
    {
        if (!IsSpecialCustomerActive)
            return;

        IsSpecialCustomerActive = false;
        IsSpecialOrderCompleted = false;
        BonusEarned = 0;

        Debug.Log("Special Order Failed!");
    }

    public void ResetSpecialEvent()
    {
        ElapsedBusinessTime = 0f;

        HasEventTriggered = false;
        IsSpecialCustomerActive = false;
        IsSpecialOrderCompleted = false;

        BonusEarned = 0;
    }
}
