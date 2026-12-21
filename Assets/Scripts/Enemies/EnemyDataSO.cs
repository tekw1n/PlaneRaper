using UnityEngine;

namespace PlaneRaper
{
    // GDD 4.1 / 10.1: one asset per enemy type.
    [CreateAssetMenu(menuName = "PlaneRaper/Enemy Data", fileName = "Enemy")]
    public class EnemyDataSO : ScriptableObject
    {
        public enum MovementType { Straight, Sine, Hold }

        public Sprite[] frames; // engine loop
        public Sprite hitSprite; // white silhouette
        public Vector2 hitboxSize = Vector2.one; // world units; the frames include flames and empty rows
        [Min(1)] public int maxHealth = 1;
        [Min(0)] public int score = 100; // before combo bonuses (GDD 4.1)
        [Min(0)] public int credits = 1;
        [Min(0)] public int blastDamage; // shockwave on death, 0 for none (GDD 3.6)
        [Min(0f)] public float speed = 5f; // world units per second, downward
        public MovementType movement;
        [Min(0f)] public float sineAmplitude = 2f; // world units, Sine only
        [Min(0f)] public float sineFrequency = 2f; // radians per second, Sine only
        public Sprite[] holdFrames; // charging loop, Hold only
        [Min(0f)] public float holdSeconds = 1.8f; // pause in the upper third of the screen, Hold only
        [Min(0)] public int shotsPerHold = 2; // Hold only
    }
}
