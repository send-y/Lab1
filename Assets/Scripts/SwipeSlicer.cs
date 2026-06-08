using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneButtonFruitNinja
{
    public class SwipeSlicer
    {
        private readonly Queue<Vector3> _trailPoints = new();
        private readonly OneButtonFruitNinjaGame _game;
        private readonly Camera _camera;
        private readonly LineRenderer _trail;
        private bool _isPointerDown;

        public SwipeSlicer(OneButtonFruitNinjaGame game, Camera camera)
        {
            _game = game;
            _camera = camera;
            _trail = CreateTrail();
        }

        public void Tick()
        {
            bool pressed = PointerInput.TryGetPosition(out Vector2 screenPosition);

            if (!pressed)
            {
                _isPointerDown = false;
                ClearTrail();
                return;
            }

            Vector3 worldPosition = _camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 10f));
            worldPosition.z = 0f;

            if (!_isPointerDown)
            {
                _isPointerDown = true;
                ClearTrail();
            }

            AddTrailPoint(worldPosition);
            SliceAt(worldPosition);
        }

        public void ClearTrail()
        {
            _trailPoints.Clear();
            _trail.positionCount = 0;
        }

        private LineRenderer CreateTrail()
        {
            GameObject trailObject = new("Swipe Trail");
            LineRenderer trail = trailObject.AddComponent<LineRenderer>();
            trail.positionCount = 0;
            trail.startWidth = 0.16f;
            trail.endWidth = 0.02f;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            trail.startColor = new Color(0.95f, 0.95f, 0.35f);
            trail.endColor = new Color(1f, 0.35f, 0.1f, 0f);
            trail.sortingOrder = 20;
            return trail;
        }

        private void AddTrailPoint(Vector3 point)
        {
            _trailPoints.Enqueue(point);

            while (_trailPoints.Count > 10)
                _trailPoints.Dequeue();

            _trail.positionCount = _trailPoints.Count;
            _trail.SetPositions(_trailPoints.ToArray());
        }

        private void SliceAt(Vector3 position)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(position, 0.45f);
            foreach (Collider2D hit in hits)
            {
                FruitItem item = hit.GetComponent<FruitItem>();
                if (item == null || item.IsSliced)
                    continue;

                _game.SliceItem(item);
            }
        }
    }

    public static class PointerInput
    {
        public static bool TryGetPosition(out Vector2 screenPosition)
        {
            if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                screenPosition = Mouse.current.position.ReadValue();
                return true;
            }

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
                return true;
            }

            screenPosition = Vector2.zero;
            return false;
        }
    }
}
