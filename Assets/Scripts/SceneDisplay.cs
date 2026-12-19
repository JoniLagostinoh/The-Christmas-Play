using TMPro;
using UnityEngine;

public class SceneDisplay : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text sceneText;

    private void OnEnable() => gameManager.RoundStarted += OnRoundStarted;
    private void OnDisable() => gameManager.RoundStarted -= OnRoundStarted;

    private void OnRoundStarted(int chapter, int total, ScenePrompt prompt, double totalScore)
    {
        sceneText.text = "Cena\r\n" + chapter + "/" + total;
    }
}