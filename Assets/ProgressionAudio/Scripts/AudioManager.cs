
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource BGMSource;
    public AudioSource SFXSource;

    [Header("Background Music")]
    public AudioClip BackgroundMusic;

    [Header("Sound Effects")]
    public AudioClip ButtonClick;
    public AudioClip Cooking;
    public AudioClip CookingComplete;
    public AudioClip ServeFood;
    public AudioClip Payment;
    public AudioClip Upgrade;
    public AudioClip Notification;
    public AudioClip Success;
    public AudioClip Failure;

    [Header("Audio Settings")]
    public bool IsMusicEnabled = true;
    public bool IsSoundEnabled = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        IsMusicEnabled =
            PlayerPrefs.GetInt("MusicEnabled", 1) == 1;

        IsSoundEnabled =
            PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

        SetMusicEnabled(IsMusicEnabled);
        SetSoundEnabled(IsSoundEnabled);

        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        if (BackgroundMusic == null)
            return;

        BGMSource.clip = BackgroundMusic;
        BGMSource.loop = true;

        if (!BGMSource.isPlaying)
            BGMSource.Play();
    }

    public void PlaySFX(AudioClip Clip)
    {
        if (IsSoundEnabled && Clip != null)
        {
            SFXSource.PlayOneShot(Clip);
        }
    }

    public void PlayButtonClick()
    {
        PlaySFX(ButtonClick);
    }

    public void SetMusicEnabled(bool Enabled)
    {
        IsMusicEnabled = Enabled;
        BGMSource.mute = !Enabled;

        PlayerPrefs.SetInt("MusicEnabled", Enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetSoundEnabled(bool Enabled)
    {
        IsSoundEnabled = Enabled;
        SFXSource.mute = !Enabled;

        PlayerPrefs.SetInt("SoundEnabled", Enabled ? 1 : 0);
        PlayerPrefs.Save();
    }
}
