using UnityEngine;
using UnityEngine.UI;

namespace PlaneRaper
{
    // GDD 9.6: run summary and personal best. Appears when the restart lockout ends, so TAP TO RETRY is always true.
    public class GameOverView : MonoBehaviour
    {
        const string BestScoreKey = "BestScore";
        const float BlinkSeconds = 0.4f;

        [SerializeField] GameSession session;
        [SerializeField] ComboManager combo;
        [SerializeField] GameObject hud;
        [SerializeField] GameObject panel;
        [SerializeField] Text scoreText;
        [SerializeField] Text bestText;
        [SerializeField] Text statsText;
        [SerializeField] Text retryText;
        [SerializeField] Color recordColor = Color.yellow;

        bool isRecord;

        void Update()
        {
            if (!session.CanRestart) return;
            if (!panel.activeSelf) Show();

            bool bright = (int)(Time.unscaledTime / BlinkSeconds) % 2 == 0;
            retryText.enabled = bright;
            if (isRecord) bestText.color = bright ? recordColor : Color.white;
        }

        void Show()
        {
            var run = combo.Run;
            // shortcut: one PlayerPrefs value, move it into the versioned save file when credits and ships are kept (GDD 10.1)
            int best = PlayerPrefs.GetInt(BestScoreKey);
            isRecord = run.Score > best;
            if (isRecord)
            {
                PlayerPrefs.SetInt(BestScoreKey, run.Score);
                PlayerPrefs.Save(); // now, because a phone may kill the app at any time
            }

            scoreText.text = run.Score.ToString("D6");
            bestText.text = isRecord ? "NEW RECORD!" : "BEST " + best.ToString("D6");
            statsText.text = $"KILLS {run.Kills}\nBEST COMBO x{run.BestCombo}\nCLOSE CALLS {run.NearMisses}\nCREDITS +{run.Credits}";
            hud.SetActive(false);
            panel.SetActive(true);
        }
    }
}
