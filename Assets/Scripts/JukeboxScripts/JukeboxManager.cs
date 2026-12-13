using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// Controls the jukebox, playback queue and song playback.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class JukeboxManager : MonoBehaviour, IJukeboxManager
    {
        public static JukeboxManager Instance { get; private set; }

        [Header("Music")]
        [SerializeField]
        private List<MusicGenre> genres =
            new List<MusicGenre>();

        [SerializeField] private bool playOnStart;

        private readonly Queue<ISong> playbackQueue =
            new Queue<ISong>();

        private AudioSource audioSource;
        private Coroutine playbackCoroutine;
        private ISong currentSong;
        private IMusicGenre currentGenre;

        private bool isLooping = false;
        private bool isGenreLooping = false;
        private List<ISong> loopGenreSongs = new List<ISong>();

        private bool isPaused = false;
        

        public event Action<ISong> SongChanged;

        public IReadOnlyList<IMusicGenre> AllGenres
        {
            get
            {
                return genres.ConvertAll(
                    genre => (IMusicGenre)genre
                );
            }
        }

        public ISong CurrentSong => currentSong;
        public bool IsPaused => isPaused;
        public bool IsLooping => isLooping;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();

            if (audioSource == null)
            {
                Debug.LogError("JukeboxManager needs an AudioSource component.");
                enabled = false;
                return;
            }

            audioSource.loop = false;
            audioSource.Stop();
        }

        private void Start()
        {
            if (!playOnStart)
                return;

            foreach (IMusicGenre genre in AllGenres)
                AddGenreToQueue(genre);

            PlayNextSong();
        }

        private void OnDestroy()
        {
            if (playbackCoroutine != null)
                StopCoroutine(playbackCoroutine);

            if (Instance == this)
                Instance = null;
        }

        /// <summary>
        /// Replaces the queue with the selected genre.
        /// </summary>
        public void PlayGenre(IMusicGenre genre)
        {
            Debug.Log("PlayGenre called");
            if (genre == null)
                return;

            StopPlaybackRoutine();
            audioSource.Stop();

            playbackQueue.Clear();
            loopGenreSongs.Clear();
            currentSong = null;
            isPaused = false;
            currentGenre = genre;

            foreach (ISong song in genre.Songs)
            {
                if (song == null || song.AudioClip == null)
                    continue;

                loopGenreSongs.Add(song);
                playbackQueue.Enqueue(song);
            }

            PlayNextSong();
        }

        /// <summary>
        /// Adds a genre's songs without interrupting playback.
        /// </summary>
        public void AddGenreToQueue(IMusicGenre genre)
        {
            if (genre == null)
                return;

            AddSongsFromGenre(genre);

            if (currentSong == null && !isPaused)
                PlayNextSong();
        }

        private void AddSongsFromGenre(IMusicGenre genre)
        {
            foreach (ISong song in genre.Songs)
            {
                if (song == null || song.AudioClip == null)
                    continue;

                // Unlock requirements are currently disabled.
                playbackQueue.Enqueue(song);
            }
        }

        /// <summary>
        /// Starts the next song in the queue.
        /// </summary>
        public void PlayNextSong()
        {
            Debug.Log("PlayNextSong called. currentGenre = " + (currentGenre != null ? currentGenre.Name : "NULL"));
            StopPlaybackRoutine();

            audioSource.Stop();
            isPaused = false;

            if (playbackQueue.Count == 0 && isGenreLooping)
            {
                foreach (ISong song in loopGenreSongs)
                    playbackQueue.Enqueue(song);
            }

            if (playbackQueue.Count == 0)
            {
                currentSong = null;
                audioSource.clip = null;
                SongChanged?.Invoke(null);
                Inheritance.CameraEvents.AnnounceMusicStopped();
                return;
            }
            currentSong = playbackQueue.Dequeue();

            audioSource.clip = currentSong.AudioClip;
            audioSource.loop = isLooping;
            audioSource.Play();
            if (currentGenre != null)
                Inheritance.CameraEvents.AnnounceMusicStarted(currentGenre.Name);

            SongChanged?.Invoke(currentSong);

            if (!audioSource.loop)
                playbackCoroutine = StartCoroutine(WaitForSongEnd());
        }

        /// <summary>
        /// Waits until the current song finishes before advancing.
        /// </summary>
        private IEnumerator WaitForSongEnd()
        {
            yield return new WaitUntil(
                () => !audioSource.isPlaying && !isPaused
            );

            playbackCoroutine = null;
            PlayNextSong();
        }

        /// <summary>
        /// Pauses or resumes the current song.
        /// </summary>
        public void TogglePause()
        {
            if (currentSong == null)
                return;

            if (isPaused)
            {
                audioSource.UnPause();
                isPaused = false;
                Inheritance.CameraEvents.AnnounceMusicStarted(currentGenre.Name);        // shake starts again
            }
            else if (audioSource.isPlaying)
            {
                audioSource.Pause();
                isPaused = true;
                Inheritance.CameraEvents.AnnounceMusicStopped();
            }
        }

        /// <summary>
        /// Sets global looping on or off.
        /// </summary>
        public void SetLooping(bool looping)
        {
            if (audioSource == null)
            {
                Debug.LogError("AudioSource is not assigned.");
                return;
            }

            isLooping = looping;
            audioSource.loop = looping;

            if (looping)
            {
                StopPlaybackRoutine();
            }
            else if (currentSong != null && playbackCoroutine == null)
            {
                playbackCoroutine = StartCoroutine(WaitForSongEnd());
            }
        }

        /// <summary>
        /// Randomizes the order of queued songs.
        /// </summary>
        public void ShuffleGenreQueue()
        {
            List<ISong> songs = new List<ISong>(playbackQueue);

            for (int i = songs.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);

                ISong temp = songs[i];
                songs[i] = songs[j];
                songs[j] = temp;
            }

            playbackQueue.Clear();

            foreach (ISong song in songs)
                playbackQueue.Enqueue(song);
        }

        private void StopPlaybackRoutine()
        {
            if (playbackCoroutine == null)
                return;

            StopCoroutine(playbackCoroutine);
            playbackCoroutine = null;
        }
        public void SetLoopGenre(bool looping)
        {
            isGenreLooping = looping;

            if (isGenreLooping && currentSong == null &&
                playbackQueue.Count == 0 && loopGenreSongs.Count > 0)
            {
                foreach (ISong song in loopGenreSongs)
                    playbackQueue.Enqueue(song);

                PlayNextSong();
            }
        }
    }
}