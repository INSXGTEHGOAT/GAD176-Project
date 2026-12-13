namespace JukeBox
{
    public interface IAudioSettings
    {
        float Volume { get; }
        void SetVolume(float volume);
    }
}