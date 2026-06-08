using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OneButtonFruitNinja
{
    public class FruitNinjaUI
    {
        private readonly List<UiClickTarget> _uiTargets = new();
        private Canvas _canvas;
        private Text _scoreText;
        private Text _livesText;
        private Text _finalScoreText;
        private GameObject _hudPanel;
        private GameObject _mainMenuPanel;
        private GameObject _pausePanel;
        private GameObject _gameOverPanel;
        private bool _wasPointerPressed;

        public FruitNinjaUI(Action startGame, Action togglePause, Action resume, Action quitGame)
        {
            SetupCanvas();
            SetupHud(togglePause);
            SetupMainMenu(startGame, quitGame);
            SetupPauseMenu(resume, startGame, quitGame);
            SetupGameOver(startGame, quitGame);
        }

        public bool HandleClick()
        {
            bool pressed = PointerInput.TryGetPosition(out Vector2 screenPosition);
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
                    target.Action?.Invoke();
                    return true;
                }
            }

            return false;
        }

        public void UpdateHud(int score, int lives)
        {
            _scoreText.text = "Score: " + score;
            _livesText.text = "Lives: " + lives;
        }

        public void ShowMainMenu()
        {
            _hudPanel.SetActive(false);
            _mainMenuPanel.SetActive(true);
            _pausePanel.SetActive(false);
            _gameOverPanel.SetActive(false);
        }

        public void ShowGame()
        {
            _hudPanel.SetActive(true);
            _mainMenuPanel.SetActive(false);
            _pausePanel.SetActive(false);
            _gameOverPanel.SetActive(false);
        }

        public void ShowPause()
        {
            _pausePanel.SetActive(true);
        }

        public void HidePause()
        {
            _pausePanel.SetActive(false);
        }

        public void ShowGameOver(int score)
        {
            _finalScoreText.text = "Final Score: " + score;
            _hudPanel.SetActive(false);
            _mainMenuPanel.SetActive(false);
            _pausePanel.SetActive(false);
            _gameOverPanel.SetActive(true);
        }

        private void SetupCanvas()
        {
            GameObject canvasObject = new("Canvas");
            _canvas = canvasObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        private void SetupHud(Action togglePause)
        {
            _hudPanel = CreateHudPanel();
            _scoreText = CreateHudText("ScoreText", "Score: 0", new Vector2(18f, -10f), 24);
            _livesText = CreateHudText("LivesText", "Lives: 3", new Vector2(18f, -42f), 24);
            CreateButton("PauseButton", "Pause", new Vector2(-16f, -12f), new Vector2(118f, 42f), togglePause);
            _hudPanel.SetActive(false);
        }

        private void SetupMainMenu(Action startGame, Action quitGame)
        {
            _mainMenuPanel = CreatePanel("MainMenuPanel", new Color(0.03f, 0.05f, 0.06f, 0.72f));
            CreatePanelText(_mainMenuPanel.transform, "Title", "FRUIT SLASH", new Vector2(0f, 120f), 42);
            CreatePanelText(_mainMenuPanel.transform, "Subtitle", "Hold and swipe to slice.", new Vector2(0f, 68f), 23);
            CreatePanelButton(_mainMenuPanel.transform, "Start", "Start", new Vector2(0f, 5f), startGame);
            CreatePanelButton(_mainMenuPanel.transform, "Quit", "Quit", new Vector2(0f, -58f), quitGame);
        }

        private void SetupPauseMenu(Action resume, Action restart, Action quitGame)
        {
            _pausePanel = CreatePanel("PausePanel", new Color(0.02f, 0.03f, 0.04f, 0.82f));
            CreatePanelText(_pausePanel.transform, "PauseTitle", "PAUSED", new Vector2(0f, 105f), 36);
            CreatePanelButton(_pausePanel.transform, "Resume", "Resume", new Vector2(0f, 35f), resume);
            CreatePanelButton(_pausePanel.transform, "Restart", "Restart", new Vector2(0f, -30f), restart);
            CreatePanelButton(_pausePanel.transform, "Quit", "Quit", new Vector2(0f, -95f), quitGame);
        }

        private void SetupGameOver(Action restart, Action quitGame)
        {
            _gameOverPanel = CreatePanel("GameOverPanel", new Color(0.08f, 0.02f, 0.02f, 0.88f));
            CreatePanelText(_gameOverPanel.transform, "GameOverTitle", "GAME OVER", new Vector2(0f, 105f), 40);
            _finalScoreText = CreatePanelText(_gameOverPanel.transform, "FinalScore", "Final Score: 0", new Vector2(0f, 45f), 26);
            CreatePanelButton(_gameOverPanel.transform, "Restart", "Restart", new Vector2(0f, -30f), restart);
            CreatePanelButton(_gameOverPanel.transform, "Quit", "Quit", new Vector2(0f, -95f), quitGame);
        }

        private GameObject CreateHudPanel()
        {
            GameObject panel = new("HudPanel");
            panel.transform.SetParent(_canvas.transform, false);
            Image image = panel.AddComponent<Image>();
            image.color = new Color(0.02f, 0.03f, 0.035f, 0.65f);

            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, 78f);
            return panel;
        }

        private Text CreateHudText(string name, string text, Vector2 anchoredPosition, int size)
        {
            GameObject textObject = new(name);
            textObject.transform.SetParent(_hudPanel.transform, false);
            Text uiText = textObject.AddComponent<Text>();
            uiText.text = text;
            uiText.font = GetDefaultFont();
            uiText.fontSize = size;
            uiText.fontStyle = FontStyle.Bold;
            uiText.alignment = TextAnchor.UpperLeft;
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
            GameObject buttonObject = BuildButton(name, text);
            buttonObject.transform.SetParent(_hudPanel.transform, false);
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
            GameObject buttonObject = BuildButton(name, text);
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(230f, 50f);
            _uiTargets.Add(new UiClickTarget(rect, action));
        }

        private GameObject BuildButton(string name, string text)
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
