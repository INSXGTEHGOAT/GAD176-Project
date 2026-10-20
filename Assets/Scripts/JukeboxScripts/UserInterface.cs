using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UserInterface : MonoBehaviour
{
    public IJukeboxManager jukeboxManager;
    public Dropdown genreDropdown;
    public Button playButton;
    public Button pauseButton;
    public Toggle loopToggle;

    void Start()
    {
        foreach (var genre in ((IJukeboxManager)jukeboxManager).AllGenres)
        {
            genreDropdown.AddOptions(new List<string> { genre.Name });
        }

        playButton.onClick.AddListener(PlaySelectedGenre);
        pauseButton.onClick.AddListener(jukeboxManager.TogglePause);
        loopToggle.onValueChanged.AddListener(isOn => jukeboxManager.ToggleSongLoop());
    }

    public void PlaySelectedGenre()
    {
        string selectedGenre = genreDropdown.options[genreDropdown.value].text;
        IMusicGenre selectedMusicGenre = ((IJukeboxManager)jukeboxManager).AllGenres.Find(g => g.Name == selectedGenre);

        if (selectedMusicGenre != null)
        {
            jukeboxManager.AddGenreToQueue(selectedMusicGenre);
            jukeboxManager.PlayNextSong();
        }
    }
}
