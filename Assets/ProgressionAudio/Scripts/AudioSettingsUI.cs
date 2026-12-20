
using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    public Toggle MusicToggle;
    public Toggle SoundToggle;

    private void Start()
    {
        MusicToggle.SetIsOnWithoutNotify(
            PlayerPrefs.GetInt("MusicEnabled", 1) == 1
        );

        SoundToggle.SetIsOnWithoutNotify(
            PlayerPrefs.GetInt("SoundEnabled", 1) == 1
        );
    }
}
