using System.Collections;
using UnityEngine;

public class AudienceScore : MonoBehaviour
{
    public enum AudienceReaction { Frown, Meh, Smile }

    [Header("Sign Animation")]
    [SerializeField] private SpriteRenderer display;     // one SpriteRenderer where the sign plays
    [SerializeField] private Sprite[] frownFrames;
    [SerializeField] private Sprite[] mehFrames;
    [SerializeField] private Sprite[] smileFrames;
    [SerializeField, Min(1f)] private float framesPerSecond = 12f;

    public double score = 0;

    private void Awake() => display.enabled = false;

    public double GetAudienceScore() => score;
    public void ApplyBuff(double value) => score += value;
    public void ResetScore() => score = 0;

    public AudienceReaction Judge(int correct, int total)
    {
        if (correct == total) return AudienceReaction.Smile;
        if (correct == 0) return AudienceReaction.Frown;
        return AudienceReaction.Meh;
    }

    // Plays the animation once and finishes on the last frame, which stays visible.
    public IEnumerator ShowSign(AudienceReaction reaction)
    {
        var frames = reaction switch
        {
            AudienceReaction.Smile => smileFrames,
            AudienceReaction.Meh => mehFrames,
            _ => frownFrames,
        };

        if (frames == null || frames.Length == 0)
        {
            Debug.LogError($"No frames set for {reaction}", this);
            yield break;
        }

        display.sprite = frames[0];
        display.enabled = true;

        float delay = 1f / framesPerSecond;
        for (int i = 1; i < frames.Length; i++)
        {
            yield return new WaitForSeconds(delay);
            display.sprite = frames[i];
        }
    }

    public void HideSign()
    {
        display.enabled = false;
    }
}