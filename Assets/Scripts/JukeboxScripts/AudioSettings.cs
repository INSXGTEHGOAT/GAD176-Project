using UnityEngine;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour, IAudioSettings
{
    [SerializeField]
    private Slider volumeSlider;

    [SerializeField]
    private AudioSource audioSource;

    public Slider VolumeSlider => volumeSlider;
    public AudioSource AudioSource => audioSource;

    public void Start()
    {
        float initialVolume = PlayerPrefs.GetFloat("Volume", 1);
        volumeSlider.value = initialVolume;
        UpdateVolume(initialVolume); // Call with an argument
        volumeSlider.onValueChanged.AddListener(UpdateVolume);
    }

    public void UpdateVolume(float volumeLevel)
    {
        audioSource.volume = volumeLevel;
        PlayerPrefs.SetFloat("Volume", volumeLevel);
        PlayerPrefs.Save();
    }
}
