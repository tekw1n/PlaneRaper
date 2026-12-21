using UnityEngine;

namespace PlaneRaper
{
    // GDD 4.1 / 10.1: one asset per enemy type.
    [CreateAssetMenu(menuName = "PlaneRaper/Enemy Data", fileName = "Enemy")]
    public class EnemyDataSO : ScriptableObject
    {
        public enum MovementType { Straight, Sine }

        public Sprite sprite;
        [Min(1)] public int maxHealth = 1;
        [Min(0f)] public float speed = 5f; // world units per second, downward
        public MovementType movement;
        [Min(0f)] public float sineAmplitude = 3f; // world units, Sine only
        [Min(0f)] public float sineFrequency = 2f; // radians per second, Sine only
    }
}
