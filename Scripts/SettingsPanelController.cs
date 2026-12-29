
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [Header("Settings Panel")]
    public GameObject settingsPanel;

    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Volume Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    private void Start()
    {
        if (musicSlider != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;

            musicSlider.SetValueWithoutNotify(
                PlayerPrefs.GetFloat("MusicVolume", 1f)
            );

            musicSlider.onValueChanged.AddListener(SetMusicVolume);
            SetMusicVolume(musicSlider.value);
        }

        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 1f;

            sfxSlider.SetValueWithoutNotify(
                PlayerPrefs.GetFloat("SFXVolume", 1f)
            );

            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
            SetSFXVolume(sfxSlider.value);
        }
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void SetMusicVolume(float volume)
    {
        Debug.Log("MUSIC SLIDER CHANGED: " + volume);

        if (audioMixer == null) return;

        float db = volume > 0f
            ? Mathf.Log10(volume) * 20f
            : -80f;

        audioMixer.SetFloat("MusicVolume", db);

        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        Debug.Log("SFX SLIDER CHANGED: " + volume);

        if (audioMixer == null) return;

        float db = volume > 0f
            ? Mathf.Log10(volume) * 20f
            : -80f;

        audioMixer.SetFloat("SFXVolume", db);

        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }
}
