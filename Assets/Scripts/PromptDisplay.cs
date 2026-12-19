using TMPro;
using UnityEngine;

public class PromptDisplay : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text promptText;

    private void OnEnable() => gameManager.RoundStarted += OnRoundStarted;
    private void OnDisable() => gameManager.RoundStarted -= OnRoundStarted;

    private void OnRoundStarted(int chapter, int total, ScenePrompt prompt, double totalScore)
    {
        promptText.text = prompt.prompt;
    }
}