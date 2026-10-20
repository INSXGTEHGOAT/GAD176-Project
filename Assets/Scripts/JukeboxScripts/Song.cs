
using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// Stores information about an individual song.
    /// </summary>
    [System.Serializable]
    public class Song : ISong
    {
        [SerializeField] private AudioClip audioClip;
        //[SerializeField] private string unlockRequirement;

        public int Id { get; private set; }
        public AudioClip AudioClip => audioClip;
        public string GenreName { get; private set; }
        //public string UnlockRequirement => unlockRequirement;

        /// <summary>
        /// Assigns the song's ID and genre automatically.
        /// Called by MusicGenre when accessing its songs.
        /// </summary>
        internal void SetSongInfo(int id, string genreName)
        {
            Id = id;
            GenreName = genreName;
        }
    }
}
