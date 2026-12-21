using NUnit.Framework;
using UnityEngine;

namespace PlaneRaper.Tests
{
    public class PlayerMovementTests
    {
        static readonly Rect Bounds = new Rect(-4f, -7f, 8f, 14f);

        [Test]
        public void MovesByDeltaTimesScale()
        {
            var result = PlayerMovement.ApplyDelta(Vector2.zero, new Vector2(10f, -20f), 0.1f, Bounds);
            Assert.AreEqual(new Vector2(1f, -2f), result);
        }

        [Test]
        public void ZeroDeltaKeepsPosition()
        {
            var start = new Vector2(1f, 2f);
            Assert.AreEqual(start, PlayerMovement.ApplyDelta(start, Vector2.zero, 0.1f, Bounds));
        }

        [Test]
        public void ClampsToBoundsOnBothAxes()
        {
            var result = PlayerMovement.ApplyDelta(new Vector2(3.9f, 6.9f), new Vector2(1000f, 1000f), 0.1f, Bounds);
            Assert.AreEqual(new Vector2(4f, 7f), result);

            result = PlayerMovement.ApplyDelta(new Vector2(-3.9f, -6.9f), new Vector2(-1000f, -1000f), 0.1f, Bounds);
            Assert.AreEqual(new Vector2(-4f, -7f), result);
        }
    }
}
