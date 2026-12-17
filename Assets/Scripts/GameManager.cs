using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static AudienceScore;

public class GameManager : MonoBehaviour
{
    private static readonly ActorRole[] PlayableRoles =
    {
        ActorRole.Santa,
        ActorRole.Rudolph,
        ActorRole.Elf,
        ActorRole.CoolElf 
    };

    [Header("Setup")]
    [SerializeField] private Difficulty difficulty;
    [SerializeField, Min(1)] private int playChapters = 5;   // scenes before the game ends
    [SerializeField, Min(0f)] private float reactionTime = 2f;

    [Header("References")]
    [SerializeField] private Cast cast;
    [SerializeField] private ActorSelection selection;
    [SerializeField] private StageDresser dresser;
    [SerializeField] private AudienceScore audience;
    [SerializeField] private Transform[] stageSpots;   // exactly 2
    [SerializeField] private List<ScenePrompt> prompts;

    // Hook your UI to these
    public event Action<int, int, ScenePrompt> RoundStarted;   // chapter, total, prompt
    public event Action<AudienceReaction> ReactionShown;
    public event Action<double, int> GameEnded;                // score, max possible

    public int Chapter { get; private set; }
    public int PlayChapters => playChapters;

    private ScenePrompt current, last;

    private void Start() => StartGame();

    public void StartGame()
    {
        if (prompts.Count == 0)
        {
            Debug.LogError("GameManager has no prompts assigned", this);
            return;
        }

        audience.ResetScore();
        Chapter = 0;
        cast.Assemble(difficulty, PlayableRoles);
        selection.SetActors(cast.Active);
        NextRound();
    }

    private void NextRound()
    {
        Chapter++;

        var options = prompts.Where(p => p != last).ToList();
        if (options.Count == 0) options = prompts;   // only one prompt available
        current = options[UnityEngine.Random.Range(0, options.Count)];
        last = current;

        selection.BeginSelection(StageDresser.PlacesPerScene);
        selection.enabled = true;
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
        ReactionShown?.Invoke(reaction);

        yield return new WaitForSeconds(reactionTime);

        dresser.UndressStage();
        cast.SendAllBackstage();

        if (Chapter >= playChapters) EndGame();
        else NextRound();
    }

    private void EndGame()
    {
        selection.enabled = false;
        int maxScore = playChapters * StageDresser.PlacesPerScene;
        Debug.Log($"Game over! Score {audience.Score}/{maxScore}");
        GameEnded?.Invoke(audience.Score, maxScore);
    }
}