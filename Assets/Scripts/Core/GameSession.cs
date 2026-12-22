using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace PlaneRaper
{
    // Run lifecycle. Game over hides the ship; after a short lockout the next fresh touch restarts instantly (GDD pillar 1).
    public class GameSession : MonoBehaviour
    {
        const int TargetFps = 60; // GDD 10.1; Unity defaults to 30 on mobile
        const float RestartLockoutSeconds = 0.5f; // real time, so a dodge touch at the moment of death does not restart

        [SerializeField] HealthController player;
        [SerializeField] TimeController time;
        [SerializeField] Explosion explosionPrefab;

        bool gameOver;
        float restartAllowedAt;

        public bool IsGameOver => gameOver;
        public bool CanRestart => gameOver && Time.unscaledTime >= restartAllowedAt;

        void Awake() => Application.targetFrameRate = TargetFps;

        void OnEnable() => player.Died += OnPlayerDied;
        void OnDisable() => player.Died -= OnPlayerDied;

        void OnPlayerDied()
        {
            gameOver = true;
            restartAllowedAt = Time.unscaledTime + RestartLockoutSeconds;
            time.EndRun();
            player.gameObject.SetActive(false);
            Instantiate(explosionPrefab).Play(player.transform.position, explosion => Destroy(explosion.gameObject));
        }

        void Update()
        {
            var pointer = Pointer.current;
            if (CanRestart && pointer != null && pointer.press.wasPressedThisFrame) Restart();
        }

        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
