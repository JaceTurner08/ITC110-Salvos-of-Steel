using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSliderController : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Volume Slider")]
    public Slider volumeSlider;

    private const string volumeParameter = "MasterVolume";
    private const string volumeSaveKey = "MasterVolume";

    private void Start()
    {
        // Load the saved volume.
        float savedVolume = PlayerPrefs.GetFloat(volumeSaveKey, 1f);

        // Set the slider to the saved value.
        volumeSlider.value = savedVolume;

        // Apply the saved volume.
        SetVolume(savedVolume);

        // Listen for slider changes.
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float volume)
    {
        // Convert the slider value (0–1) into decibels.
        float decibels = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;

        audioMixer.SetFloat(volumeParameter, decibels);

        // Save the setting.
        PlayerPrefs.SetFloat(volumeSaveKey, volume);
        PlayerPrefs.Save();
    }
}
