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
    [SerializeField] private float curtainAnimationTime;


    [Space]


    [SerializeField, Min(1f)] private int easyDiffChapterCount = 8;
    [SerializeField, Min(1f)] private int mediumDiffChapterCount = 15;
    [SerializeField, Min(1f)] private int hardDiffChapterCount = 20;
    [SerializeField, Min(1f)] private int masterDiffChapterCount = 30; //Halucinating difficulties rn, Reference to number of rounds in the Jam Quiz


    [Space]


    [SerializeField, Min(1f)] private float easyPromptDuration;
    [SerializeField, Min(1f)] private float mediumPromptDuration;
    [SerializeField, Min(1f)] private float hardPromptDuration;
    [SerializeField, Min(1f)] private float masterPromptDuration;


    [SerializeField] private int basePointValue = 2;

    [Header("References")]
    [SerializeField] private Cast cast;
    [SerializeField] private ActorSelection selection;
    [SerializeField] private StageDresser dresser;
    [SerializeField] private AudienceScore audience;
    [SerializeField] private List<ScenePrompt> prompts;
    

    [Space]

    [Header("Backstage Animation")]
    [SerializeField] private Animator backstageAnimator;
    [SerializeField] private float backstageRiseTime = 0.75f;   // must match clip length (idk why?)
    [SerializeField] private float backstageLowerTime = 0.75f;
    private static readonly int MoveBackgroundHash = Animator.StringToHash("MoveBackground");

    [Space]
    [SerializeField, Min(0f)] private float signHoldTime = 1.5f;
    [Space]

    [Header("Data Vizualization")]
    [SerializeField] public double totalScore = 0f;
    [SerializeField] public List<string> foundActors;
    [SerializeField] private int consecutiveWins = 0;
    [SerializeField] private int consecutiveLoses = 0;
    [SerializeField] private float promptDuration;

    // Use later for UI
    public event Action<int, int, ScenePrompt> RoundStarted;   // chapter, total, prompt
    public event Action<AudienceReaction> ReactionShown;
    public event Action<double, int> GameEnded;                // score, max possible

    public int Chapter { get; private set; }
    public int PlayChapters => playChapters;

    private ScenePrompt current, last;



    // Next to your other events
    public event Action<float> PromptProgress;   // 0 -> 1 over promptDuration

    IEnumerator WaitforPromptOnScreen(float duration)
    {
        PromptProgress?.Invoke(0f);

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            PromptProgress?.Invoke(t / duration);
            yield return null;
        }

        PromptProgress?.Invoke(1f);
        print("Time's Up!");
        OnConfirm();
    }





    private void Start()
    {
        totalScore = 0f;
        consecutiveLoses = 0;
        consecutiveWins = 0;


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
        UpdateDataViaDifficulty(difficulty);
        selection.SetActors(cast.Active);
        NextRound();
    }

    private void UpdateDataViaDifficulty(Difficulty difficulty)
    { //See? I can do Switch satements rather than Walls of Ifs
        switch (difficulty)
        {
            case Difficulty.Easy:
                playChapters = easyDiffChapterCount;
                promptDuration = easyPromptDuration;
                break;

            case Difficulty.Medium:
                playChapters = mediumDiffChapterCount;
                promptDuration = mediumPromptDuration;
                break;

            case Difficulty.Hard:
                playChapters = hardDiffChapterCount;
                promptDuration = hardPromptDuration;
                break;

            case Difficulty.Master:
                playChapters = masterDiffChapterCount;
                promptDuration = masterPromptDuration;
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

    // Activated when the Time runs out
    public void OnConfirm()
    {
       // if (!selection.IsFull) return;
        selection.enabled = false;
        StartCoroutine(RunScene());
    }

    private IEnumerator RunScene()
    {
        // Rise Backstage
        backstageAnimator.SetBool(MoveBackgroundHash, true);
        yield return new WaitForSeconds(backstageRiseTime);


        dresser.DressStage(current);
        int correct = ActorPlacer.Resolve(dresser.Places, selection.selectedActors, cast.Active);

        var reaction = audience.Judge(correct, dresser.Places.Count);
        audience.ApplyBuff(correct);
        
        AttributeScore(reaction, correct);
        ReactionShown?.Invoke(reaction);

        //Curtain Animation
        print("Curtain Animationg here!");
        yield return new WaitForSeconds(curtainAnimationTime);

        //Signs Up here!
        print(reaction);
        yield return new WaitForSeconds(reactionTime);

        yield return audience.ShowSign(reaction);
        yield return new WaitForSeconds(signHoldTime);

        foreach (var actor in cast.Active) actor.EmptyBalls();

       audience.HideSign();   // drops while the backstage lowers
        backstageAnimator.SetBool(MoveBackgroundHash, false);


        yield return new WaitForSeconds(backstageLowerTime);

        //Reset actors' balls
        foreach (var actor in cast.Active) 
        {
            actor.EmptyBalls();
        }


        //Backstage Going back down
        backstageAnimator.SetBool(MoveBackgroundHash, false);


        yield return new WaitForSeconds(backstageLowerTime);


        dresser.UndressStage();
        

        if (Chapter >= playChapters) EndGame();
        else NextRound();
    }


    void AttributeScore(AudienceReaction audienceReaction, int correctAmmountOfActorsGuessed)
    {
        int correctMultiplier = 9; //Sequence is (0->9, 1->18, 2->27), so multiplying makes sense
        int addedScore = 0;
        switch (audienceReaction)
        {
            case AudienceReaction.Smile:

                addedScore = (correctMultiplier * (correctAmmountOfActorsGuessed + 1)) * basePointValue; //(9*(2+1))*X = 9*3*X = 27X
                break;
            case AudienceReaction.Meh:
                addedScore = (correctMultiplier * (correctAmmountOfActorsGuessed + 1)) * basePointValue;//(9*(1+1))*X = 9*2*X = 18X
                break;
            case AudienceReaction.Frown:
                addedScore = (correctMultiplier * (correctAmmountOfActorsGuessed + 1)) * basePointValue;//(9*(0+1))*X = 9*1*X = 9X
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