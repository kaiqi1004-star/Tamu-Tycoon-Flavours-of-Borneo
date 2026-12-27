
using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    public Toggle MusicToggle;
    public Toggle SoundToggle;

    private void OnEnable()
    {
        MusicToggle.SetIsOnWithoutNotify(
            PlayerPrefs.GetInt("MusicEnabled", 1) == 1
        );

        SoundToggle.SetIsOnWithoutNotify(
            PlayerPrefs.GetInt("SoundEnabled", 1) == 1
        );

        MusicToggle.onValueChanged.AddListener(OnMusicChanged);
        SoundToggle.onValueChanged.AddListener(OnSoundChanged);
    }

    private void OnDisable()
    {
        MusicToggle.onValueChanged.RemoveListener(OnMusicChanged);
        SoundToggle.onValueChanged.RemoveListener(OnSoundChanged);
    }

    private void OnMusicChanged(bool enabled)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicEnabled(enabled);
        }
    }

    private void OnSoundChanged(bool enabled)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSoundEnabled(enabled);
        }
    }
}
