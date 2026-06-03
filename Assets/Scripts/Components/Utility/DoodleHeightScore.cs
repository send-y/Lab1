using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays score based on the highest vertical position reached by a target.
/// </summary>
public class DoodleHeightScore : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("UI")]
    [SerializeField] private Text scoreText;
    [SerializeField] private string prefix = "Score: ";

    [Header("Score")]
    [SerializeField] private float pointsPerUnit = 10f;

    private float startY;
    private float highestDeltaY;

    private void Start()
    {
        ResetScore();
    }

    private void Update()
    {
        if (target == null) return;

        float currentDeltaY = target.position.y - startY;
        if (currentDeltaY > highestDeltaY)
        {
            highestDeltaY = currentDeltaY;
            UpdateText();
        }
    }

    public void ResetScore()
    {
        startY = target != null ? target.position.y : 0f;
        highestDeltaY = 0f;
        UpdateText();
    }

    private void UpdateText()
    {
        if (scoreText == null) return;

        int score = Mathf.Max(0, Mathf.FloorToInt(highestDeltaY * pointsPerUnit));
        scoreText.text = prefix + score;
    }
}
