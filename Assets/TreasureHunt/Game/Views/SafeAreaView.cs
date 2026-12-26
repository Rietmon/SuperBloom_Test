using UnityEngine;

namespace TreasureHunt.Game
{
    /// <summary>Keeps its rect inside the part of the screen that is free of notches and rounded corners.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaView : MonoBehaviour
    {
        private Rect _safeArea;
        private Vector2 _screenSize;

        private void OnEnable()
        {
            Apply(Screen.safeArea, new Vector2(Screen.width, Screen.height));
        }

        // Checked every frame: turning the phone upside down moves the notch but does not change the screen size.
        private void Update()
        {
            var screenSize = new Vector2(Screen.width, Screen.height);
            if (Screen.safeArea == _safeArea && screenSize == _screenSize) return;

            Apply(Screen.safeArea, screenSize);
        }

        private void Apply(Rect safeArea, Vector2 screenSize)
        {
            _safeArea = safeArea;
            _screenSize = screenSize;

            var rect = (RectTransform)transform;
            rect.anchorMin = safeArea.min / screenSize;
            rect.anchorMax = safeArea.max / screenSize;
        }
    }
}
