using System.Collections.Generic;

public interface IJukeboxManager
{
    List<IMusicGenre> AllGenres { get; }

    void AddGenreToQueue(IMusicGenre genre);
    void PlayNextSong();
    void TogglePause();
    void ToggleSongLoop();
    void ShuffleGenreQueue();
}
