namespace AudioManagement
{
    public interface IAudioSettings
    {
        float Volume { get; }
        void SetVolume(float volume);
    }
}