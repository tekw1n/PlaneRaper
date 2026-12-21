using UnityEngine;
using UnityEngine.UI;

namespace PlaneRaper
{
    // GDD 9.2: score, combo and credits at the top edge, plus short combo messages (GDD 3.3).
    public class HudView : MonoBehaviour
    {
        const float MessageSeconds = 1f;
        const float MessageBlinkSeconds = 0.1f;
        const float FadedAlpha = 0.35f; // combo text right before the combo runs out

        static readonly (int combo, string text)[] Messages =
        {
            (10, "GREAT!"), (25, "UNSTOPPABLE!"), (50, "COSMIC!"), (75, "BEYOND LIMIT!"),
        };

        [SerializeField] ComboManager combo;
        [SerializeField] Text scoreText;
        [SerializeField] Text comboText;
        [SerializeField] Text messageText;
        [SerializeField] Text creditsText;
        [SerializeField] Color messageColor = Color.yellow;

        int shownScore = -1;
        int shownCredits = -1;
        int shownCombo;
        float messageLeft;

        void Update()
        {
            var run = combo.Run;
            if (run.Score != shownScore) scoreText.text = (shownScore = run.Score).ToString("D6");
            if (run.Credits != shownCredits) creditsText.text = "CR " + (shownCredits = run.Credits);
            if (run.Combo != shownCombo) ShowCombo(run.Combo);

            var color = comboText.color;
            color.a = Mathf.Lerp(FadedAlpha, 1f, run.ComboTimeNormalized);
            comboText.color = color;

            messageLeft -= Time.deltaTime;
            messageText.enabled = messageLeft > 0f;
            messageText.color = (int)(Mathf.Max(0f, messageLeft) / MessageBlinkSeconds) % 2 == 0 ? messageColor : Color.white;
        }

        void ShowCombo(int count)
        {
            comboText.enabled = count >= 2;
            comboText.text = "COMBO x" + count;

            string message = MessageFor(shownCombo, count);
            shownCombo = count;
            if (message == null) return;
            messageText.text = message;
            messageLeft = MessageSeconds;
        }

        /// <returns>The highest message passed between the two combo counts, or null. Several kills can land in one frame.</returns>
        public static string MessageFor(int before, int after)
        {
            string text = null;
            foreach (var message in Messages)
                if (before < message.combo && after >= message.combo) text = message.text;
            return text;
        }
    }
}
