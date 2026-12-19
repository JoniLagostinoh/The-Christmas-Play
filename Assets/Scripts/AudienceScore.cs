using System.Collections;
using UnityEngine;

public class AudienceScore : MonoBehaviour
{
    public enum AudienceReaction { Frown, Meh, Smile }

    [Header("Signs")]
    [SerializeField] private SpriteRenderer[] signs;
    [SerializeField] private Sprite frownSprite;
    [SerializeField] private Sprite mehSprite;
    [SerializeField] private Sprite smileSprite;

    [Header("Motion")]
    [SerializeField] private Vector3 hiddenOffset = new Vector3(0f, -3f, 0f);
    [SerializeField, Min(0.01f)] private float riseTime = 0.4f;
    [SerializeField, Min(0.01f)] private float lowerTime = 0.3f;
    [SerializeField, Min(0f)] private float staggerDelay = 0f;   // e.g. 0.05 for a wave

    public double score = 0;

    private Vector3[] shownPos;
    private Vector3[] hiddenPos;

    private void Awake() => InitSigns();

    // Runs once. Each sign remembers the spot you placed it at in the Scene view
    // and starts hidden below it.
    private void InitSigns()
    {
        if (shownPos != null) return;

        shownPos = new Vector3[signs.Length];
        hiddenPos = new Vector3[signs.Length];

        for (int i = 0; i < signs.Length; i++)
        {
            shownPos[i] = signs[i].transform.localPosition;
            hiddenPos[i] = shownPos[i] + hiddenOffset;
            signs[i].transform.localPosition = hiddenPos[i];
        }
    }

    public double GetAudienceScore() => score;
    public void ApplyBuff(double value) => score += value;
    public void ResetScore() => score = 0;

    public AudienceReaction Judge(int correct, int total)
    {
        if (correct == total) return AudienceReaction.Smile;
        if (correct == 0) return AudienceReaction.Frown;
        return AudienceReaction.Meh;
    }

    public IEnumerator ShowSign(AudienceReaction reaction)
    {
        InitSigns();

        var sprite = reaction switch
        {
            AudienceReaction.Smile => smileSprite,
            AudienceReaction.Meh => mehSprite,
            _ => frownSprite,
        };
        foreach (var s in signs) s.sprite = sprite;

        yield return SlideAll(true, riseTime);
    }

    public IEnumerator HideSign()
    {
        InitSigns();
        yield return SlideAll(false, lowerTime);
    }

    // Moves every sign at once, each between its own hidden and shown position.
    private IEnumerator SlideAll(bool show, float duration)
    {
        int n = signs.Length;
        var from = new Vector3[n];
        for (int i = 0; i < n; i++) from[i] = signs[i].transform.localPosition;

        float total = duration + staggerDelay * (n - 1);

        for (float t = 0f; t < total; t += Time.deltaTime)
        {
            for (int i = 0; i < n; i++)
            {
                float local = Mathf.Clamp01((t - i * staggerDelay) / duration);
                float k = Mathf.SmoothStep(0f, 1f, local);
                signs[i].transform.localPosition =
                    Vector3.Lerp(from[i], show ? shownPos[i] : hiddenPos[i], k);
            }
            yield return null;
        }

        for (int i = 0; i < n; i++)
            signs[i].transform.localPosition = show ? shownPos[i] : hiddenPos[i];
    }
}