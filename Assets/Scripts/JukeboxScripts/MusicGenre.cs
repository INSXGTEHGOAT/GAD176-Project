
using System.Collections.Generic;
using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// Stores a genre and its collection of songs.
    /// </summary>
    [System.Serializable]
    public class MusicGenre : IMusicGenre
    {
        [SerializeField] private string genreName;

        [SerializeField]
        private List<Song> songs = new List<Song>();

        public string Name => genreName;

        public IEnumerable<ISong> Songs
        {
            get
            {
                for (int i = 0; i < songs.Count; i++)
                {
                    Song song = songs[i];

                    if (song == null)
                        continue;

                    song.SetSongInfo(i + 1, genreName);

                    yield return song;
                }
            }
        }
    }
}
