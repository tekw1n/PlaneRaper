using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace PlaneRaper.Tests
{
    public class ReactorTests
    {
        static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

        // GDD 3.6: without this a chain could not start.
        [Test]
        public void BlastKillsAnotherReactor()
        {
            var reactor = Load<EnemyDataSO>("Assets/Data/Enemies/Reactor.asset");
            Assert.GreaterOrEqual(reactor.blastDamage, reactor.maxHealth);
        }

        [TestCase("Scout")]
        [TestCase("Weaver")]
        [TestCase("Striker")]
        [TestCase("Shooter")]
        public void OtherEnemiesDoNotBlast(string enemy)
        {
            Assert.AreEqual(0, Load<EnemyDataSO>($"Assets/Data/Enemies/{enemy}.asset").blastDamage);
        }

        [Test]
        public void DrawnRingMatchesTheBlastRadius()
        {
            var shockwave = new SerializedObject(Load<Shockwave>("Assets/Prefabs/Shockwave.prefab"));
            var frames = shockwave.FindProperty("frames");
            var last = (Sprite)frames.GetArrayElementAtIndex(frames.arraySize - 1).objectReferenceValue;
            Assert.AreEqual(shockwave.FindProperty("radius").floatValue, last.bounds.extents.x, 0.1f);
        }
    }
}
