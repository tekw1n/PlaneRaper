using UnityEngine;
using UnityEngine.UI;

namespace PlaneRaper
{
    // GDD 9.2: health, score, combo and credits at the top edge, the Fever bar and slow-motion gauge at the bottom,
    // plus short messages (GDD 3.2, 3.3, 3.5, 3.7).
    public class HudView : MonoBehaviour
    {
        const float MessageSeconds = 1f;
        const float MessageBlinkSeconds = 0.1f;
        const float FeverPulseSeconds = 0.12f;
        const int HealthIcons = 5; // hearts drawn in the health sprites
        const float FadedAlpha = 0.35f; // combo text right before the combo runs out

        static readonly (int combo, string text)[] Messages =
        {
            (10, "GREAT!"), (25, "UNSTOPPABLE!"), (50, "COSMIC!"), (75, "BEYOND LIMIT!"),
        };

        [SerializeField] ComboManager combo;
        [SerializeField] FeverController fever;
        [SerializeField] HealthController player;
        [SerializeField] TimeController time;
        [SerializeField] WorldSpeed speed;
        [SerializeField] Text scoreText;
        [SerializeField] Text comboText;
        [SerializeField] Text messageText;
        [SerializeField] Text creditsText;
        [SerializeField] Image feverFill;
        [SerializeField] Image healthSlots; // empty hearts
        [SerializeField] Image healthFill;
        [SerializeField] Image slowMoFill;
        [SerializeField] Color messageColor = Color.yellow;
        [SerializeField] Color chargeColor = Color.cyan;
        [SerializeField] Color rechargeColor = Color.gray; // slow-motion not ready yet

        int shownScore = -1;
        int shownCredits = -1;
        int shownCombo;
        int shownNearMisses;
        bool shownFever;
        float messageLeft;

        void OnEnable() => speed.LeveledUp += ShowSpeedUp;
        void OnDisable() => speed.LeveledUp -= ShowSpeedUp;

        void Start() => healthSlots.fillAmount = (float)player.Health / HealthIcons;

        void Update()
        {
            var run = combo.Run;
            if (run.Score != shownScore) scoreText.text = (shownScore = run.Score).ToString("D6");
            if (run.Credits != shownCredits) creditsText.text = "CR " + (shownCredits = run.Credits);
            if (run.NearMisses != shownNearMisses) ShowNearMiss(run.NearMisses); // first, so every other message wins
            if (run.Combo != shownCombo) ShowCombo(run.Combo);
            healthFill.fillAmount = (float)player.Health / HealthIcons;
            slowMoFill.fillAmount = time.SlowMoCharge;
            slowMoFill.color = time.IsSlowMoActive || time.SlowMoCharge >= 1f ? chargeColor : rechargeColor;
            ShowFever(); // after the combo, so FEVER! wins when one kill earns both messages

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
            if (message != null) ShowMessage(message);
        }

        void ShowSpeedUp() => ShowMessage("SPEED UP!");

        void ShowNearMiss(int count)
        {
            shownNearMisses = count;
            if (messageLeft <= 0f) ShowMessage("CLOSE CALL!");
        }

        void ShowFever()
        {
            if (fever.IsActive && !shownFever) ShowMessage("FEVER!");
            shownFever = fever.IsActive;

            feverFill.fillAmount = fever.BarNormalized;
            bool bright = (int)(fever.SecondsLeft / FeverPulseSeconds) % 2 == 1;
            feverFill.color = !fever.IsActive ? chargeColor : bright ? Color.white : messageColor;
        }

        void ShowMessage(string text)
        {
            messageText.text = text;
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
