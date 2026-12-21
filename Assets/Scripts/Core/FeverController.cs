using UnityEngine;

namespace PlaneRaper
{
    // Runs Fever and its opening punch. ComboManager reports the kills, so a kill is scored before it can start Fever.
    public class FeverController : MonoBehaviour
    {
        const float HitstopSeconds = 0.06f; // GDD 3.5
        const float ShakePixels = 6f;

        [SerializeField] GameBalanceSO balance;
        [SerializeField] TimeController time;
        [SerializeField] CameraShake shake;

        FeverState state;

        public bool IsActive => state.IsActive;
        public float SecondsLeft => state.SecondsLeft;
        public float BarNormalized => state.BarNormalized;

        void Awake() => state = new FeverState(balance);

        public void AddKill(int combo)
        {
            if (!state.AddKill(combo)) return;
            time.Hitstop(HitstopSeconds);
            shake.Play(ShakePixels);
        }

        void Update() => state.Tick(Time.deltaTime);
    }
}
