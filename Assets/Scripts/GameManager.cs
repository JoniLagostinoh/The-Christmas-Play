using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using static AudienceScore;

public class GameManager : MonoBehaviour
{
    [SerializeField] private  List<ActorRole> PlayableRoles;

    [Header("Setup")]
    [SerializeField] private Difficulty difficulty;
    [SerializeField, Min(1)] private int playChapters = 5;   // scenes before the game ends
    [SerializeField, Min(0f)] private float reactionTime = 2f;
    [SerializeField, Min(1f)] private float promptDuration = 15f;
    [Space]
    [SerializeField, Min(1f)] private int easyDiffChapterCount = 8;
    [SerializeField, Min(1f)] private int mediumDiffChapterCount = 15;
    [SerializeField, Min(1f)] private int hardDiffChapterCount = 20;
    [SerializeField, Min(1f)] private int masterDiffChapterCount = 30; //Halucinating difficulties rn, Reference to number of rounds in the Jam Quiz
    [SerializeField] public List<string> foundActors;


    [Header("References")]
    [SerializeField] private Cast cast;
    [SerializeField] private ActorSelection selection;
    [SerializeField] private StageDresser dresser;
    [SerializeField] private AudienceScore audience;
    [SerializeField] private Transform[] stageSpots;   // exactly 2
    [SerializeField] private List<ScenePrompt> prompts;
   

    // Use later for UI
    public event Action<int, int, ScenePrompt> RoundStarted;   // chapter, total, prompt
    public event Action<AudienceReaction> ReactionShown;
    public event Action<double, int> GameEnded;                // score, max possible

    public int Chapter { get; private set; }
    public int PlayChapters => playChapters;

    private ScenePrompt current, last;

    [SerializeField] public static double totalScore = 0f;


    private void Start()
    {
        totalScore = 0f;
        StartGame();
    }


    public void StartGame()
    {
        if (prompts.Count == 0)
        {
            Debug.LogError("GameManager has no prompts assigned");
            return;
        }

        audience.ResetScore();
        Chapter = 0;
        cast.Assemble(difficulty, PlayableRoles);
        UpdateChapterNumber(difficulty);
        selection.SetActors(cast.Active);
        NextRound();
    }

    private void UpdateChapterNumber(Difficulty difficulty)
    { //See? I can do Switch satements rather than Walls of Ifs
        switch (difficulty)
        {
            case Difficulty.Easy:
                playChapters = easyDiffChapterCount;
                break;
            case Difficulty.Medium:
                playChapters = mediumDiffChapterCount;
                break;
            case Difficulty.Hard:
                playChapters = hardDiffChapterCount;
                break;
            case Difficulty.Master:
                playChapters = masterDiffChapterCount;
                break;
        }
            
    }

    IEnumerator WaitforPromptOnScreen(float duration)
    {
            yield return new WaitForSeconds(duration);
        print("Time's Up!");
        OnConfirm();
    }


    private void NextRound()
    {
        Chapter++;

        var options = prompts.Where(p => p != last).ToList();
        if (options.Count == 0) options = prompts;   // only one prompt available
        current = options[UnityEngine.Random.Range(0, options.Count)];
        last = current;

        selection.BeginSelection(StageDresser.placesPerScene);
        selection.enabled = true;
        StartCoroutine(WaitforPromptOnScreen(promptDuration));
        RoundStarted?.Invoke(Chapter, playChapters, current);
    }

    // Hook this to the Confirm button (enable it when selection.IsFull)
    public void OnConfirm()
    {
        if (!selection.IsFull) return;
        selection.enabled = false;
        StartCoroutine(RunScene());
    }

    private IEnumerator RunScene()
    {
        dresser.DressStage(current, stageSpots);
        int correct = ActorPlacer.Resolve(dresser.placesInScene, selection.selectedActors);

        var reaction = audience.Judge(correct, dresser.placesInScene.Count);
        audience.ApplyBuff(correct);
        print(reaction);
        AttributeScore(reaction);

        ReactionShown?.Invoke(reaction);

        yield return new WaitForSeconds(reactionTime);

        dresser.UndressStage();
        cast.SendAllBackstage();

        if (Chapter >= playChapters) EndGame();
        else NextRound();
    }


    void AttributeScore(AudienceReaction audienceReaction)
    {
        int addedScore = 0;
        switch (audienceReaction)
        {
            case AudienceReaction.Smile:
                addedScore = 3;
                break;
            case AudienceReaction.Meh:
                addedScore = 2;
                break;
            case AudienceReaction.Fown:
                addedScore = 1;
                break;
        }


        totalScore += addedScore;
    }

    private void EndGame()
    {
        selection.enabled = false;
        int maxScore = playChapters * StageDresser.placesPerScene;
        Debug.Log($"Final Score: " + audience.score/maxScore );
        GameEnded?.Invoke(audience.score, maxScore);
    }
}