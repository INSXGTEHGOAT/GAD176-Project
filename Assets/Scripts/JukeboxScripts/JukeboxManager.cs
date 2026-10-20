using System.Collections.Generic;
using UnityEngine;

public class JukeboxManager : MonoBehaviour, IJukeboxManager
{
    [SerializeField]
    private List<MusicGenre> genres = new List<MusicGenre>();

    private Queue<Song> playbackQueue = new Queue<Song>();
    private Song currentSong;
    private bool isLooping = false;
    private bool isPaused = false;

    public List<IMusicGenre> AllGenres => genres; // Use the interface type

    void Start()
    {
        foreach (var genre in genres)
        {
            foreach (var song in ((MusicGenre)genre).Songs)
            {
                if (string.IsNullOrEmpty(song.UnlockRequirement) || CheckUnlockRequirement(song.UnlockRequirement))
                {
                    playbackQueue.Enqueue(song);
                }
            }
        }

        PlayNextSong();
    }

    public void AddGenreToQueue(IMusicGenre genre)
    {
        foreach (var song in ((MusicGenre)genre).Songs)
        {
            if (string.IsNullOrEmpty(song.UnlockRequirement) || CheckUnlockRequirement(song.UnlockRequirement))
            {
                playbackQueue.Enqueue(song);
            }
        }
    }

    public void PlayNextSong()
    {
        if (playbackQueue.Count > 0)
        {
            ISong nextSong = playbackQueue.Dequeue();
            AudioSource audioSource = GetComponent<AudioSource>();
            audioSource.clip = ((Song)nextSong).AudioClip;
            audioSource.loop = nextSong.IsLooped || isLooping;
            audioSource.Play();
            isPaused = false;
        }
        else
        {
            Debug.LogWarning("No more songs in the queue.");
        }
    }

    public void TogglePause()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            isPaused = true;
        }
        else if (!isPaused)
        {
            audioSource.Play();
            isPaused = false;
        }
    }

    public void ToggleSongLoop()
    {
        isLooping = !isLooping;
        if (currentSong != null)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            audioSource.loop = currentSong.IsLooped || isLooping;
        }
    }

    public void ShuffleGenreQueue()
    {
        List<Song> songList = new List<Song>(playbackQueue);
        System.Random rng = new System.Random();
        int n = songList.Count;

        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            Song value = songList[k];
            songList[k] = songList[n];
            songList[n] = value;
        }

        playbackQueue.Clear();
        foreach (var song in songList)
        {
            playbackQueue.Enqueue(song);
        }
    }

    private bool CheckUnlockRequirement(string requirement)
    {
        // Implement your unlock requirement logic here
        return true; // For simplicity, assume all requirements are met
    }
}
