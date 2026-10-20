using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MusicGenre
{
    public string Name;
    [SerializeField] private List<Song> songs = new List<Song>();

    public List<ISong> Songs => songs; // Use the interface type

    public void AddSong(Song song)
    {
        songs.Add(song);
    }
}
