using UnityEngine;

namespace PlaneRaper
{
    // GDD 9.5. The scene calls Pause and Resume on pointer down, not on release: the touch never reaches the ship as a shot or
    // a lift into slow-motion, and after Resume the finger is already on the screen to steer.
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] TimeController time;
        [SerializeField] GameSession session;
        [SerializeField] GameObject panel;

        public void Pause()
        {
            if (!session.IsGameOver) Show(true);
        }

        public void Resume() => Show(false);

        // The app went to the background; the player must not come back into a running fight.
        void OnApplicationPause(bool paused)
        {
            if (paused) Pause();
        }

        void Show(bool paused)
        {
            time.SetPaused(paused);
            panel.SetActive(paused);
        }
    }
}
