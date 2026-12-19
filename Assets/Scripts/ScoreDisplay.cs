using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text scoreText;

    private void OnEnable() => gameManager.RoundStarted += OnRoundStarted;
    private void OnDisable() => gameManager.RoundStarted -= OnRoundStarted;

    private void OnRoundStarted(int chapter, int total, ScenePrompt prompt, double totalScore)
    {
        scoreText.text = "Pontos\r\n" + totalScore;
    }
}