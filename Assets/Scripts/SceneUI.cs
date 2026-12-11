using UnityEngine;
using UnityEngine.UI;

namespace RelayYard
{
    [RequireComponent(typeof(SceneLoader))]
    public sealed class SceneUI : MonoBehaviour
    {
        public enum ScreenMode { Menu, Game, Win }
        [SerializeField] private ScreenMode screenMode = ScreenMode.Menu;
        private GridEscape.GameController controller;
        private SceneLoader loader;
        [SerializeField] private Text progressLabel;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Text currentTimeLabel;
        [SerializeField] private Text bestTimeLabel;
        [SerializeField] private Text clearTimeLabel;
        [SerializeField] private Text recordLabel;
        [SerializeField] private Text resultTitle;
        [SerializeField] private Text resultMessage;

        private void Awake() => loader = GetComponent<SceneLoader>();

        private void Start()
        {
            if (screenMode == ScreenMode.Game)
                controller = FindAnyObjectByType<GridEscape.GameController>();
            if (musicVolumeSlider != null && AudioDirector.Instance != null)
                musicVolumeSlider.SetValueWithoutNotify(AudioDirector.Instance.MusicVolume);
            if (screenMode == ScreenMode.Win) Update();
        }

        private void Update()
        {
            if (screenMode == ScreenMode.Game)
            {
                if (progressLabel != null)
                {
                    string status = controller == null ? "GUARD: --" : "GUARD: " + controller.State.ToString().ToUpperInvariant();
                    if (progressLabel.text != status) progressLabel.text = status;
                }
                if (currentTimeLabel != null)
                    currentTimeLabel.text = RelayRunClock.Active == null
                        ? "00:00.00"
                        : RelayRunClock.FormatTime(RelayRunClock.Active.ElapsedSeconds);
                if (bestTimeLabel != null)
                    bestTimeLabel.text = RelayRunClock.HasBest
                        ? "BEST " + RelayRunClock.FormatTime(RelayRunClock.BestSeconds)
                        : "BEST --:--.--";
            }
            else if (screenMode == ScreenMode.Win)
            {
                if (resultTitle != null)
                {
                    resultTitle.text = !RelayRunClock.HasLastAttempt ? "RESULT" : RelayRunClock.LastWon ? "Escaped!" : "Caught!";
                    resultTitle.color = !RelayRunClock.HasLastAttempt || RelayRunClock.LastWon
                        ? new Color(.32f, .8f, .82f, 1f)
                        : new Color(1f, .45f, .35f, 1f);
                }
                if (resultMessage != null) resultMessage.text = RelayRunClock.LastWon ? "You reached the exit." : "The guard caught you. Try again.";
                if (clearTimeLabel != null)
                    clearTimeLabel.text = RelayRunClock.HasLastAttempt
                        ? RelayRunClock.FormatTime(RelayRunClock.LastClearSeconds)
                        : "--:--.--";
                if (bestTimeLabel != null)
                    bestTimeLabel.text = RelayRunClock.HasBest
                        ? RelayRunClock.FormatTime(RelayRunClock.BestSeconds)
                        : "--:--.--";
                if (recordLabel != null)
                    recordLabel.text = RelayRunClock.HasLastClear && RelayRunClock.LastWasRecord
                        ? "NEW BEST" : "";
            }
        }

        public void OnMusicVolumeChanged(float value)
        {
            if (AudioDirector.Instance != null)
                AudioDirector.Instance.SetMusicVolume(value);
        }

#if UNITY_EDITOR
        public void EditorConfigure(ScreenMode mode) => screenMode = mode;

        public void EditorUseCanvasUI(Text label, Slider volume)
        {
            progressLabel = label;
            musicVolumeSlider = volume;
        }

        public void EditorBindModernUI(Text status, Text time,
            Text best, Text clear, Text newRecord)
        {
            progressLabel = status;
            currentTimeLabel = time;
            bestTimeLabel = best;
            clearTimeLabel = clear;
            recordLabel = newRecord;
            musicVolumeSlider = null;
        }
#endif
    }
}
