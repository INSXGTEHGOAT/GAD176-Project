using UnityEngine;

namespace JukeBox
{
    public interface ISong
    {
        int Id { get; }
        AudioClip AudioClip { get; }
        string GenreName { get; }
       // string UnlockRequirement { get; }
    }
}