using UnityEngine;
using UnityEngine.UI;

public interface IAudioSettings
{
    Slider VolumeSlider { get; }
    AudioSource AudioSource { get; }

    void Start();
    void UpdateVolume(float volumeLevel);
}
