using System;
using System.Collections.Generic;

namespace AudioManagement
{
    public interface IJukeboxManager
    {
        IReadOnlyList<IMusicGenre> AllGenres { get; }

        ISong CurrentSong { get; }
        bool IsPaused { get; }
        bool IsLooping { get; }

        event Action<ISong> SongChanged;

        void PlayGenre(IMusicGenre genre);
        void AddGenreToQueue(IMusicGenre genre);
        void PlayNextSong();
        void TogglePause();
        void SetLooping(bool looping);
        void ShuffleGenreQueue();
    }
}