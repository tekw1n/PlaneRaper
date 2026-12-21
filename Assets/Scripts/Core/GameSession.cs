using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace PlaneRaper
{
    // Run lifecycle. Game over hides the ship; the next fresh touch restarts instantly (GDD pillar 1).
    public class GameSession : MonoBehaviour
    {
        [SerializeField] HealthController player;

        bool gameOver;

        void OnEnable() => player.Died += OnPlayerDied;
        void OnDisable() => player.Died -= OnPlayerDied;

        void OnPlayerDied()
        {
            gameOver = true;
            player.gameObject.SetActive(false);
        }

        void Update()
        {
            var pointer = Pointer.current;
            if (gameOver && pointer != null && pointer.press.wasPressedThisFrame) Restart();
        }

        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
