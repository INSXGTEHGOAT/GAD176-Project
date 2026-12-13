using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JukeBox 
{
    public class UserInterface : MonoBehaviour
    {
        [SerializeField] private JukeboxManager jukeboxManager;
        [SerializeField] private GameObject controlsPanel;

        [Header("Controls")]
        [SerializeField] private TMP_Dropdown genreDropdown;
        [SerializeField] private Button playButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button shuffleButton;
        [SerializeField] private Toggle loopToggle;
        [SerializeField] private Toggle loopGenreToggle;


        private void Start()
        {
            if (jukeboxManager == null)
                jukeboxManager = JukeboxManager.Instance;

            if (jukeboxManager == null)
            {
                Debug.LogError("JukeboxManager was not found.");
                enabled = false;
                return;
            }

            if (genreDropdown == null ||
                playButton == null ||
                pauseButton == null ||
                loopToggle == null ||
                loopGenreToggle == null)
            {
                Debug.LogError("Assign all required UI references.");
                enabled = false;
                return;
            }

            // Start with looping settings turned off.
            jukeboxManager.SetLooping(false);
            jukeboxManager.SetLoopGenre(false);

            loopToggle.SetIsOnWithoutNotify(false);
            loopGenreToggle.SetIsOnWithoutNotify(false);

            PopulateGenres();

            playButton.onClick.AddListener(PlaySelectedGenre);
            pauseButton.onClick.AddListener(jukeboxManager.TogglePause);

            loopToggle.onValueChanged.AddListener(jukeboxManager.SetLooping);
            loopGenreToggle.onValueChanged.AddListener(jukeboxManager.SetLoopGenre);

            if (nextButton != null)
                nextButton.onClick.AddListener(jukeboxManager.PlayNextSong);

            if (shuffleButton != null)
                shuffleButton.onClick.AddListener(jukeboxManager.ShuffleGenreQueue);
            
            if (controlsPanel != null)
                controlsPanel.SetActive(false);
        }


        private void PopulateGenres()
        {
            genreDropdown.ClearOptions();

            List<string> names = new List<string>();

            foreach (IMusicGenre genre in jukeboxManager.AllGenres)
                names.Add(genre.Name);

            genreDropdown.AddOptions(names);
        }

        public void PlaySelectedGenre()
        {
            int index = genreDropdown.value;
            IReadOnlyList<IMusicGenre> genres =
                jukeboxManager.AllGenres;

            if (index < 0 || index >= genres.Count)
                return;

            jukeboxManager.PlayGenre(genres[index]);
        }

        private void OnDestroy()
        {
            if (playButton != null)
                playButton.onClick.RemoveListener(PlaySelectedGenre);

            if (pauseButton != null && jukeboxManager != null)
                pauseButton.onClick.RemoveListener(
                    jukeboxManager.TogglePause
                );

            if (nextButton != null && jukeboxManager != null)
                nextButton.onClick.RemoveListener(
                    jukeboxManager.PlayNextSong
                );

            if (shuffleButton != null && jukeboxManager != null)
                shuffleButton.onClick.RemoveListener(
                    jukeboxManager.ShuffleGenreQueue
                );

            if (loopToggle != null && jukeboxManager != null)
                loopToggle.onValueChanged.RemoveListener(
                    jukeboxManager.SetLooping
                );
        }
        public void OnLoopGenreChanged(bool isOn)
        {
            JukeboxManager.Instance.SetLoopGenre(isOn);
        }
        public void OpenInterFace()
        {
            if (controlsPanel != null)
                controlsPanel.SetActive(true);
        }

        public void CloseInterFace()
        {
            if (controlsPanel != null)
                controlsPanel.SetActive(false);
        }
    }
}