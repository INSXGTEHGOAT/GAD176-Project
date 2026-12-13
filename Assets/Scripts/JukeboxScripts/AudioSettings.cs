using UnityEngine;
using UnityEngine.UI;

namespace JukeBox
{
    public class AudioSettings : MonoBehaviour, IAudioSettings
    {
        private const string VolumeKey = "Volume";

        [SerializeField] private Slider volumeSlider;
        [SerializeField] private AudioSource audioSource;

        public float Volume => audioSource.volume;

        private void Awake()
        {
            if (audioSource == null)
            {
                Debug.LogError("Assign an AudioSource.");
                enabled = false;
                return;
            }

            float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
            SetVolume(savedVolume);

            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(savedVolume);
                volumeSlider.onValueChanged.AddListener(SetVolume);
            }
        }

        public void SetVolume(float volume)
        {
            volume = Mathf.Clamp01(volume);
            audioSource.volume = volume;
            PlayerPrefs.SetFloat(VolumeKey, volume);
        }

        private void OnDestroy()
        {
            if (volumeSlider != null)
                volumeSlider.onValueChanged.RemoveListener(SetVolume);
        }
    }
}