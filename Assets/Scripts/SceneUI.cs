using UnityEngine;
using UnityEngine.UI;

namespace RelayYard
{
    [RequireComponent(typeof(SceneLoader))]
    public sealed class SceneUI : MonoBehaviour
    {
        public enum ScreenMode { Menu, Game, Win }
        [SerializeField] private ScreenMode screenMode = ScreenMode.Menu;
        [SerializeField] private Text currentTimeLabel;
        [SerializeField] private Text bestTimeLabel;
        [SerializeField] private Text clearTimeLabel;
        [SerializeField] private Text recordLabel;
        [SerializeField] private Text resultTitle;

        private void Start()
        {
            if (screenMode == ScreenMode.Win) RefreshResult();
        }

        private void Update()
        {
            if (screenMode != ScreenMode.Game) return;
            if (currentTimeLabel != null)
                currentTimeLabel.text = RelayRunClock.Active == null
                    ? "00:00.00"
                    : RelayRunClock.FormatTime(RelayRunClock.Active.ElapsedSeconds);
            if (bestTimeLabel != null)
                bestTimeLabel.text = RelayRunClock.HasBest
                    ? "BEST " + RelayRunClock.FormatTime(RelayRunClock.BestSeconds)
                    : "BEST --:--.--";
        }

        private void RefreshResult()
        {
            string outcome = GridEscape.GameController.LastOutcome;
            if (resultTitle != null)
            {
                resultTitle.text = outcome == "ESCAPED" ? "Escaped!" : outcome == "CAUGHT" ? "Caught!" : "RESULT";
                resultTitle.color = outcome == "CAUGHT"
                    ? new Color(1f, .45f, .35f, 1f)
                    : new Color(.32f, .8f, .82f, 1f);
            }
            if (clearTimeLabel != null)
                clearTimeLabel.text = RelayRunClock.HasLastAttempt && !string.IsNullOrEmpty(outcome)
                    ? RelayRunClock.FormatTime(RelayRunClock.LastClearSeconds)
                    : "--:--.--";
            if (bestTimeLabel != null)
                bestTimeLabel.text = RelayRunClock.HasBest
                    ? RelayRunClock.FormatTime(RelayRunClock.BestSeconds)
                    : "--:--.--";
            if (recordLabel != null)
                recordLabel.text = outcome == "ESCAPED" && RelayRunClock.LastWasRecord ? "NEW BEST" : "";
        }
    }
}
