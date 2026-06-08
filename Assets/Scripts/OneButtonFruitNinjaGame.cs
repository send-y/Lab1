using UnityEngine;
using UnityEngine.InputSystem;

namespace OneButtonFruitNinja
{
    public class OneButtonFruitNinjaGame : MonoBehaviour
    {
        private const int MaxLives = 5;
        private const float TargetAspect = 9f / 16f;

        private Camera _camera;
        private FruitNinjaAssets _assets;
        private FruitSpawner _spawner;
        private SwipeSlicer _slicer;
        private FruitNinjaUI _ui;
        private int _score;
        private int _lives;
        private bool _isPlaying;
        private bool _isPaused;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindFirstObjectByType<OneButtonFruitNinjaGame>() != null)
                return;

            new GameObject("OneButtonFruitNinjaGame").AddComponent<OneButtonFruitNinjaGame>();
        }

        private void Awake()
        {
            Time.timeScale = 1f;
            _assets = new FruitNinjaAssets();
            _camera = SetupCamera();
            SetupBackground();

            _spawner = new FruitSpawner(this, _assets);
            _slicer = new SwipeSlicer(this, _camera);
            _ui = new FruitNinjaUI(StartGame, TogglePause, Resume, ShowMainMenu);
            ShowMainMenu();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && _isPlaying)
                TogglePause();

            if (_ui.HandleClick())
            {
                _slicer.ClearTrail();
                return;
            }

            if (!_isPlaying || _isPaused)
                return;

            _slicer.Tick();
            _spawner.Tick(_score);
        }

        public void SliceItem(FruitItem item)
        {
            if (!_isPlaying || item == null || item.IsSliced)
                return;

            item.Slice();

            if (item.IsBomb)
            {
                _lives--;
                _ui.UpdateHud(_score, _lives);

                if (_lives <= 0)
                    GameOver();

                return;
            }

            _score++;

            if (item.IsHealingFruit)
                _lives = Mathf.Min(MaxLives, _lives + 1);

            _ui.UpdateHud(_score, _lives);
        }

        public void MissFruit()
        {
            if (!_isPlaying)
                return;

            _lives--;
            _ui.UpdateHud(_score, _lives);

            if (_lives <= 0)
                GameOver();
        }

        private Camera SetupCamera()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new("Main Camera");
                camera = cameraObject.AddComponent<Camera>();
                cameraObject.tag = "MainCamera";
                cameraObject.AddComponent<AudioListener>();
            }

            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.backgroundColor = new Color(0.08f, 0.14f, 0.18f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            ConfigurePortraitViewport(camera);
            return camera;
        }

        private void ConfigurePortraitViewport(Camera camera)
        {
            float currentAspect = (float)Screen.width / Screen.height;
            Rect rect = new(0f, 0f, 1f, 1f);

            if (currentAspect > TargetAspect)
            {
                rect.width = TargetAspect / currentAspect;
                rect.x = (1f - rect.width) * 0.5f;
            }
            else if (currentAspect < TargetAspect)
            {
                rect.height = currentAspect / TargetAspect;
                rect.y = (1f - rect.height) * 0.5f;
            }

            camera.rect = rect;
        }

        private void SetupBackground()
        {
            Sprite background = _assets.GetBackground();
            if (background == null)
                return;

            GameObject backgroundObject = new("Background");
            SpriteRenderer renderer = backgroundObject.AddComponent<SpriteRenderer>();
            renderer.sprite = background;
            renderer.sortingOrder = -20;
            backgroundObject.transform.position = Vector3.zero;

            float screenHeight = _camera.orthographicSize * 2f;
            float screenWidth = screenHeight * _camera.aspect;
            float scaleX = screenWidth / background.bounds.size.x;
            float scaleY = screenHeight / background.bounds.size.y;
            float scale = Mathf.Max(scaleX, scaleY);
            backgroundObject.transform.localScale = new Vector3(scale, scale, 1f);
        }

        private void StartGame()
        {
            _score = 0;
            _lives = 3;
            _isPlaying = true;
            _isPaused = false;
            Time.timeScale = 1f;
            _spawner.Reset();
            _slicer.ClearTrail();
            _ui.UpdateHud(_score, _lives);
            _ui.ShowGame();
        }

        private void ShowMainMenu()
        {
            _isPlaying = false;
            _isPaused = false;
            Time.timeScale = 1f;
            _spawner.ClearItems();
            _slicer.ClearTrail();
            _ui.UpdateHud(_score, _lives);
            _ui.ShowMainMenu();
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
            _ui.ShowPause();
        }

        private void Resume()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            _ui.HidePause();
        }

        private void GameOver()
        {
            _isPlaying = false;
            _isPaused = false;
            Time.timeScale = 1f;
            _slicer.ClearTrail();
            _ui.ShowGameOver(_score);
        }
    }
}
