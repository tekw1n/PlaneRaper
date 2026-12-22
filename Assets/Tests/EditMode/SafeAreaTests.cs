using NUnit.Framework;
using UnityEngine;

namespace PlaneRaper.Tests
{
    public class SafeAreaTests
    {
        [Test]
        public void FullScreenFillsTheCanvas()
        {
            var (min, max) = SafeArea.Anchors(new Rect(0f, 0f, 1080f, 1920f), new Vector2(1080f, 1920f));
            Assert.AreEqual(Vector2.zero, min);
            Assert.AreEqual(Vector2.one, max);
        }

        [Test]
        public void NotchAndGestureBarAreLeftFree()
        {
            var (min, max) = SafeArea.Anchors(new Rect(0f, 60f, 1080f, 2220f), new Vector2(1080f, 2400f));
            Assert.AreEqual(new Vector2(0f, 0.025f), min);
            Assert.AreEqual(1f, max.x, 0.0001f);
            Assert.AreEqual(0.95f, max.y, 0.0001f);
        }
    }
}
