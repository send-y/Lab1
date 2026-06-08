using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace OneButtonFruitNinja
{
    public class OneButtonFruitNinjaGame : MonoBehaviour
    {
        private const float BottomLimit = -6.2f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindFirstObjectByType<OneButtonFruitNinjaGame>() != null)
                return;

            new GameObject("OneButtonFruitNinjaGame").AddComponent<OneButtonFruitNinjaGame>();
        }

        private readonly List<FruitItem> _items = new();
        private Camera _camera;
        private LineRenderer _trail;
        private Canvas _canvas;
        private Text _scoreText;
        private Text _livesText;
        private Text _finalScoreText;
        private GameObject _mainMenuPanel;
        private GameObject _pausePanel;
        private GameObject _gameOverPanel;
        private Sprite _circleSprite;
        private readonly List<UiClickTarget> _uiTargets = new();
        private float _spawnTimer;
        private int _score;
        private int _lives;
        private bool _isPlaying;
        private bool _isPaused;
        private bool _isPointerDown;
        private bool _wasPointerPressed;
        private readonly Queue<Vector3> _trailPoints = new();

        private void Awake()
        {
            Time.timeScale = 1f;
            CreateCircleSprite();
            SetupCamera();
            SetupTrail();
            SetupUI();
            ShowMainMenu();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && _isPlaying)
                TogglePause();

            if (HandleUiClick())
                return;

            if (!_isPlaying || _isPaused)
                return;

            HandleSwipeInput();
            UpdateSpawner();
            CleanupMissedItems();
        }

        private void CreateCircleSprite()
        {
            const int size = 96;
            Texture2D texture = new(size, size);
            Color clear = new(1f, 1f, 1f, 0f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    texture.SetPixel(x, y, distance < size * 0.45f ? Color.white : clear);
                }
            }

            texture.Apply();
            _circleSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void SetupCamera()
        {
            _camera = Camera.main;
            if (_camera == null)
            {
                GameObject cameraObject = new("Main Camera");
                _camera = cameraObject.AddComponent<Camera>();
                cameraObject.tag = "MainCamera";
                cameraObject.AddComponent<AudioListener>();
            }

            _camera.transform.position = new Vector3(0f, 0f, -10f);
            _camera.orthographic = true;
            _camera.orthographicSize = 5f;
            _camera.backgroundColor = new Color(0.08f, 0.14f, 0.18f);
            _camera.clearFlags = CameraClearFlags.SolidColor;
        }

        private void SetupTrail()
        {
            GameObject trailObject = new("Swipe Trail");
            _trail = trailObject.AddComponent<LineRenderer>();
            _trail.positionCount = 0;
            _trail.startWidth = 0.16f;
            _trail.endWidth = 0.02f;
            _trail.material = new Material(Shader.Find("Sprites/Default"));
            _trail.startColor = new Color(0.95f, 0.95f, 0.35f);
            _trail.endColor = new Color(1f, 0.35f, 0.1f, 0f);
            _trail.sortingOrder = 20;
        }

        private void SetupUI()
        {
            GameObject canvasObject = new("Canvas");
            _canvas = canvasObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();

            _scoreText = CreateText("ScoreText", "Score: 0", new Vector2(20f, -20f), TextAnchor.UpperLeft, 28);
            _livesText = CreateText("LivesText", "Lives: 3", new Vector2(20f, -58f), TextAnchor.UpperLeft, 28);
            CreateButton("PauseButton", "Pause", new Vector2(-80f, -35f), new Vector2(130f, 45f), TogglePause);

            _mainMenuPanel = CreatePanel("MainMenuPanel", new Color(0.05f, 0.08f, 0.1f, 0.88f));
            CreatePanelText(_mainMenuPanel.transform, "Title", "ONE BUTTON FRUIT SLASH", new Vector2(0f, 120f), 38);
            CreatePanelText(_mainMenuPanel.transform, "Subtitle", "One action: hold and swipe to slice fruit.", new Vector2(0f, 72f), 22);
            CreatePanelButton(_mainMenuPanel.transform, "Start", "Start Game", new Vector2(0f, 10f), StartGame);
            CreatePanelButton(_mainMenuPanel.transform, "Quit", "Quit", new Vector2(0f, -55f), QuitGame);

            _pausePanel = CreatePanel("PausePanel", new Color(0.02f, 0.03f, 0.04f, 0.82f));
            CreatePanelText(_pausePanel.transform, "PauseTitle", "PAUSED", new Vector2(0f, 105f), 36);
            CreatePanelButton(_pausePanel.transform, "Resume", "Resume", new Vector2(0f, 35f), Resume);
            CreatePanelButton(_pausePanel.transform, "Restart", "Restart", new Vector2(0f, -30f), StartGame);
            CreatePanelButton(_pausePanel.transform, "Quit", "Quit", new Vector2(0f, -95f), QuitGame);

            _gameOverPanel = CreatePanel("GameOverPanel", new Color(0.08f, 0.02f, 0.02f, 0.88f));
            CreatePanelText(_gameOverPanel.transform, "GameOverTitle", "GAME OVER", new Vector2(0f, 105f), 40);
            _finalScoreText = CreatePanelText(_gameOverPanel.transform, "FinalScore", "Final Score: 0", new Vector2(0f, 45f), 26);
            CreatePanelButton(_gameOverPanel.transform, "Restart", "Restart", new Vector2(0f, -30f), StartGame);
            CreatePanelButton(_gameOverPanel.transform, "Quit", "Quit", new Vector2(0f, -95f), QuitGame);

            _pausePanel.SetActive(false);
            _gameOverPanel.SetActive(false);
        }

        private Text CreateText(string name, string text, Vector2 anchoredPosition, TextAnchor anchor, int size)
        {
            GameObject textObject = new(name);
            textObject.transform.SetParent(_canvas.transform, false);
            Text uiText = textObject.AddComponent<Text>();
            uiText.text = text;
            uiText.font = GetDefaultFont();
            uiText.fontSize = size;
            uiText.fontStyle = FontStyle.Bold;
            uiText.alignment = anchor;
            uiText.color = Color.white;

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(300f, 42f);
            return uiText;
        }

        private GameObject CreatePanel(string name, Color color)
        {
            GameObject panel = new(name);
            panel.transform.SetParent(_canvas.transform, false);
            Image image = panel.AddComponent<Image>();
            image.color = color;
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
            return panel;
        }

        private Text CreatePanelText(Transform parent, string name, string text, Vector2 anchoredPosition, int size)
        {
            GameObject textObject = new(name);
            textObject.transform.SetParent(parent, false);
            Text uiText = textObject.AddComponent<Text>();
            uiText.text = text;
            uiText.font = GetDefaultFont();
            uiText.fontSize = size;
            uiText.fontStyle = FontStyle.Bold;
            uiText.alignment = TextAnchor.MiddleCenter;
            uiText.color = Color.white;

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(650f, 52f);
            return uiText;
        }

        private void CreateButton(string name, string text, Vector2 anchoredPosition, Vector2 size, Action action)
        {
            GameObject buttonObject = BuildButton(name, text, action);
            buttonObject.transform.SetParent(_canvas.transform, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            _uiTargets.Add(new UiClickTarget(rect, action));
        }

        private void CreatePanelButton(Transform parent, string name, string text, Vector2 anchoredPosition, Action action)
        {
            GameObject buttonObject = BuildButton(name, text, action);
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(230f, 50f);
            _uiTargets.Add(new UiClickTarget(rect, action));
        }

        private GameObject BuildButton(string name, string text, Action action)
        {
            GameObject buttonObject = new(name);
            Image image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.95f, 0.65f, 0.18f);
            buttonObject.AddComponent<Button>();

            GameObject labelObject = new("Text");
            labelObject.transform.SetParent(buttonObject.transform, false);
            Text label = labelObject.AddComponent<Text>();
            label.text = text;
            label.font = GetDefaultFont();
            label.fontSize = 22;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.1f, 0.07f, 0.02f);

            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.sizeDelta = Vector2.zero;
            labelRect.anchoredPosition = Vector2.zero;

            return buttonObject;
        }

        private Font GetDefaultFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        private bool HandleUiClick()
        {
            bool pressed = TryGetPointerPosition(out Vector2 screenPosition);
            bool justPressed = pressed && !_wasPointerPressed;
            _wasPointerPressed = pressed;

            if (!justPressed)
                return false;

            foreach (UiClickTarget target in _uiTargets)
            {
                if (target.Rect == null || !target.Rect.gameObject.activeInHierarchy)
                    continue;

                if (RectTransformUtility.RectangleContainsScreenPoint(target.Rect, screenPosition, null))
                {
                    _isPointerDown = false;
                    ClearTrail();
                    target.Action?.Invoke();
                    return true;
                }
            }

            return false;
        }

        private void StartGame()
        {
            ClearItems();
            _score = 0;
            _lives = 3;
            _spawnTimer = 0.4f;
            _isPlaying = true;
            _isPaused = false;
            Time.timeScale = 1f;
            UpdateHud();

            _mainMenuPanel.SetActive(false);
            _pausePanel.SetActive(false);
            _gameOverPanel.SetActive(false);
        }

        private void ShowMainMenu()
        {
            _isPlaying = false;
            _isPaused = false;
            Time.timeScale = 1f;
            UpdateHud();

            _mainMenuPanel.SetActive(true);
            _pausePanel.SetActive(false);
            _gameOverPanel.SetActive(false);
        }

        private void TogglePause()
        {
            if (!_isPlaying)
                return;

            if (_isPaused)
                Resume();
            else
                Pause();
        }

        private void Pause()
        {
            _isPaused = true;
            Time.timeScale = 0f;
            _pausePanel.SetActive(true);
        }

        private void Resume()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            _pausePanel.SetActive(false);
        }

        private void QuitGame()
        {
            ShowMainMenu();
        }

        private void GameOver()
        {
            _isPlaying = false;
            _isPaused = false;
            Time.timeScale = 1f;
            _finalScoreText.text = "Final Score: " + _score;
            _gameOverPanel.SetActive(true);
        }

        private void UpdateHud()
        {
            _scoreText.text = "Score: " + _score;
            _livesText.text = "Lives: " + _lives;
        }

        private void UpdateSpawner()
        {
            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer > 0f)
                return;

            SpawnItem(Random.value < 0.18f);
            float difficulty = Mathf.Clamp01(_score / 25f);
            _spawnTimer = Random.Range(0.55f, 0.95f) - difficulty * 0.25f;
        }

        private void SpawnItem(bool isBomb)
        {
            GameObject itemObject = new(isBomb ? "Bomb" : "Fruit");
            itemObject.transform.position = new Vector3(Random.Range(-4.1f, 4.1f), BottomLimit, 0f);
            itemObject.transform.localScale = Vector3.one * (isBomb ? 0.62f : Random.Range(0.55f, 0.82f));

            SpriteRenderer renderer = itemObject.AddComponent<SpriteRenderer>();
            renderer.sprite = _circleSprite;
            renderer.color = isBomb ? new Color(0.04f, 0.04f, 0.04f) : RandomFruitColor();
            renderer.sortingOrder = isBomb ? 4 : 3;

            CircleCollider2D collider = itemObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;

            Rigidbody2D body = itemObject.AddComponent<Rigidbody2D>();
            body.gravityScale = 1f;
            body.linearVelocity = new Vector2(Random.Range(-2.6f, 2.6f), Random.Range(9f, 12f));
            body.angularVelocity = Random.Range(-220f, 220f);

            FruitItem item = itemObject.AddComponent<FruitItem>();
            item.Initialize(isBomb, renderer, body);
            _items.Add(item);
        }

        private Color RandomFruitColor()
        {
            Color[] colors =
            {
                new(0.95f, 0.16f, 0.12f),
                new(0.2f, 0.85f, 0.25f),
                new(1f, 0.72f, 0.12f),
                new(0.9f, 0.2f, 0.8f),
                new(0.2f, 0.65f, 1f)
            };

            return colors[Random.Range(0, colors.Length)];
        }

        private void HandleSwipeInput()
        {
            bool pressed = TryGetPointerPosition(out Vector2 screenPosition);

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

        private bool TryGetPointerPosition(out Vector2 screenPosition)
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

        private void AddTrailPoint(Vector3 point)
        {
            _trailPoints.Enqueue(point);

            while (_trailPoints.Count > 10)
                _trailPoints.Dequeue();

            _trail.positionCount = _trailPoints.Count;
            _trail.SetPositions(_trailPoints.ToArray());
        }

        private void ClearTrail()
        {
            _trailPoints.Clear();
            _trail.positionCount = 0;
        }

        private void SliceAt(Vector3 position)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(position, 0.45f);
            foreach (Collider2D hit in hits)
            {
                FruitItem item = hit.GetComponent<FruitItem>();
                if (item == null || item.IsSliced)
                    continue;

                if (item.IsBomb)
                {
                    item.Slice();
                    GameOver();
                    return;
                }

                item.Slice();
                _score++;
                UpdateHud();
            }
        }

        private void CleanupMissedItems()
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                FruitItem item = _items[i];
                if (item == null)
                {
                    _items.RemoveAt(i);
                    continue;
                }

                if (!item.IsSliced && !item.IsBomb && item.transform.position.y < BottomLimit)
                {
                    _lives--;
                    UpdateHud();
                    Destroy(item.gameObject);
                    _items.RemoveAt(i);

                    if (_lives <= 0)
                        GameOver();
                }
                else if (item.transform.position.y < BottomLimit - 1.5f)
                {
                    Destroy(item.gameObject);
                    _items.RemoveAt(i);
                }
            }
        }

        private void ClearItems()
        {
            foreach (FruitItem item in _items)
            {
                if (item != null)
                    Destroy(item.gameObject);
            }

            _items.Clear();
            ClearTrail();
        }
    }

    public class FruitItem : MonoBehaviour
    {
        public bool IsBomb { get; private set; }
        public bool IsSliced { get; private set; }

        private SpriteRenderer _renderer;
        private Rigidbody2D _body;

        public void Initialize(bool isBomb, SpriteRenderer renderer, Rigidbody2D body)
        {
            IsBomb = isBomb;
            _renderer = renderer;
            _body = body;
        }

        public void Slice()
        {
            if (IsSliced)
                return;

            IsSliced = true;

            Collider2D itemCollider = GetComponent<Collider2D>();
            if (itemCollider != null)
                itemCollider.enabled = false;

            if (_body != null)
            {
                _body.linearVelocity = new Vector2(Random.Range(-2f, 2f), Random.Range(2f, 4f));
                _body.angularVelocity = Random.Range(-540f, 540f);
            }

            StartCoroutine(PlaySliceAnimation());
        }

        private IEnumerator PlaySliceAnimation()
        {
            float timer = 0f;
            Vector3 startScale = transform.localScale;
            Color startColor = _renderer != null ? _renderer.color : Color.white;
            Color endColor = IsBomb ? Color.red : Color.white;

            while (timer < 0.25f)
            {
                timer += Time.deltaTime;
                float t = timer / 0.25f;
                transform.localScale = Vector3.Lerp(startScale, startScale * 1.45f, t);

                if (_renderer != null)
                    _renderer.color = Color.Lerp(startColor, endColor, t);

                yield return null;
            }

            Destroy(gameObject);
        }
    }

    public readonly struct UiClickTarget
    {
        public UiClickTarget(RectTransform rect, Action action)
        {
            Rect = rect;
            Action = action;
        }

        public RectTransform Rect { get; }
        public Action Action { get; }
    }
}
