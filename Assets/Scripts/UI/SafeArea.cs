using UnityEngine;

namespace PlaneRaper
{
    // Keeps its children clear of notches and rounded corners (GDD 8.3). Sits directly below a full-screen canvas.
    [RequireComponent(typeof(RectTransform))]
    public class SafeArea : MonoBehaviour
    {
        Rect applied;

        void Update()
        {
            if (Screen.safeArea == applied) return;

            applied = Screen.safeArea;
            var rect = (RectTransform)transform;
            (rect.anchorMin, rect.anchorMax) = Anchors(applied, new Vector2(Screen.width, Screen.height));
        }

        public static (Vector2 min, Vector2 max) Anchors(Rect safeArea, Vector2 screen) => (safeArea.min / screen, safeArea.max / screen);
    }
}
