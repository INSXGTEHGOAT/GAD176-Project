using UnityEngine;

public interface ISong
{
    int Id { get; }
    AudioClip AudioClip { get; }
    string GenreName { get; }
    bool IsLooped { get; set; }
    string UnlockRequirement { get; }
}
