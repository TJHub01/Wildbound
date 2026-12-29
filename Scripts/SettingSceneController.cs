
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsSceneController : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Volume Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    private const string MusicKey = "MusicVolume";
    private const string SFXKey = "SFXVolume";

    private void Start()
    {
        // Load saved volume settings
        float savedMusic = PlayerPrefs.GetFloat(MusicKey, 1f);
        float savedSFX = PlayerPrefs.GetFloat(SFXKey, 1f);

        musicSlider.value = savedMusic;
        sfxSlider.value = savedSFX;

        // Connect slider events
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);

        // Apply saved volume
        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);
    }

    public void SetMusicVolume(float volume)
    {
        float db = volume > 0f
            ? Mathf.Log10(volume) * 20f
            : -80f;

        audioMixer.SetFloat("MusicVolume", db);

        PlayerPrefs.SetFloat(MusicKey, volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        float db = volume > 0f
            ? Mathf.Log10(volume) * 20f
            : -80f;

        audioMixer.SetFloat("SFXVolume", db);

        PlayerPrefs.SetFloat(SFXKey, volume);
        PlayerPrefs.Save();
    }

    public void ExitToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
