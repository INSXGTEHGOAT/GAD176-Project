using UnityEngine;

[System.Serializable]
public class Song : ISong
{
    public int Id;
    [SerializeField] private AudioClip audioClip; // Use serialized field for easier reference in Unity Inspector

    public string GenreName { get; set; }
    public bool IsLooped { get; set; } = false;
    public string UnlockRequirement { get; set; } = "";

    int ISong.Id => Id;
    AudioClip ISong.AudioClip => audioClip;
    string ISong.GenreName => GenreName;
    bool ISong.IsLooped
    {
        get => IsLooped;
        set => IsLooped = value;
    }
    string ISong.UnlockRequirement => UnlockRequirement;

    // Optional: Method to assign AudioClip from Unity Editor
    public void AssignAudioClip(AudioClip clip)
    {
        audioClip = clip;
    }
}
