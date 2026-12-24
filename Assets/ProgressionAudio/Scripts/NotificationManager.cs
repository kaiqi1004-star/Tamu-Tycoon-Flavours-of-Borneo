
using UnityEngine;
using TMPro;

public class NotificationManager : MonoBehaviour
{
    public DayManager DayManager;
    public DayConfiguration DayConfiguration;

    public GameObject NotificationPanel;
    public TMP_Text TitleText;
    public TMP_Text MessageText;

    private void Start()
    {
        DayManager.SyncDayFromFinance();
        ShowDayNotification();
    }

    public void ShowDayNotification()
    {
        int dayIndex = DayManager.CurrentDay - 1;

        TitleText.text =
            DayConfiguration.NotificationTitles[dayIndex];

        MessageText.text =
            DayConfiguration.NotificationMessages[dayIndex];

        NotificationPanel.SetActive(true);
    }

    public void CloseNotification()
    {
        NotificationPanel.SetActive(false);
    }
}
