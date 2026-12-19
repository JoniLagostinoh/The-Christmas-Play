using UnityEngine;

public class PromptBar : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform fill;   // the fill sprite (child of the bar frame)

    private Vector3 fullScale;

    private void Awake()
    {
        fullScale = fill.localScale;
        SetProgress(0f);
    }

    private void OnEnable() => gameManager.PromptProgress += SetProgress;
    private void OnDisable() => gameManager.PromptProgress -= SetProgress;

    private void SetProgress(float t)
    {
        var s = fullScale;
        s.x = fullScale.x * Mathf.Clamp01(t);
        fill.localScale = s;
    }
}