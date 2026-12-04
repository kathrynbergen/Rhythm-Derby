using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private AccuracySnapper accuracySnapper;
    [SerializeField] private TempoManager tempoManager;
    [SerializeField] private PitcherSpriteAnimator Pitcher;
    [SerializeField] private BatterSpriteAnimator Batter;
    [SerializeField] private BallAnimator Ball;
    [SerializeField] private AccuracyTracker accuracyTracker;

    private bool didBatterSwingWhenPitcherInput = false;
    private bool isBatterSwinging = false;
    private bool didBatterSwingThisPitch = false;
    
    [SerializeField] private AudioClip pitcherWindupClip;
    [SerializeField] private AudioClip pitcherThrowClip;
    [SerializeField] private AudioClip pitcherLongWindupClip;
    
    private bool isPitcherAllowedInput = true;
    private bool isBatterAllowedInput = true;
    private int[] beatPattern;

    private int targetPitchBeat = -1; // Intended pitch beat - for snapping
    private int targetSwingBeat = -1;

    public void InitializeSpriteColors()
    {
        Pitcher.SetColor(false); // Right-side pitcher starts blue
        Batter.SetColor(true);   // Left-side batter starts red
    }
    
    public void Pause(InputAction.CallbackContext context)
    {
        if (!context.performed || GameManager.Instance == null) return;

        if (GameManager.Instance.CurrentState is StateGamePaused) GameManager.Instance.ResumeFromPause();
        else if (GameManager.Instance.CurrentState is PlayingGameState) GameManager.Instance.ChangeState(new StateGamePaused(GameManager.Instance));
    }
    
    public void ResetPlayers()
    {
        StopAllCoroutines();

        isPitcherAllowedInput = true;
        isBatterAllowedInput = true;

        targetPitchBeat = -1;
        targetSwingBeat = -1;

        beatPattern = null;
        
        Pitcher.ChangeToIdleSprite();
        Batter.ChangeToIdleSprite();
    }
    
    // Player one always uses J. Which play J triggers depends on the current half.
    public void PlayerOneInput(InputAction.CallbackContext context)
    {
        if (!context.performed || InputsAreLocked()) return;

        PlayerData data = FindPlayerData();
        if (data == null) return;

        if (data.PlayerOneIsPitching)
        {
            if (!isPitcherAllowedInput) return;
            isPitcherAllowedInput = false;
            StartPitch();
        }
        else
        {
            if (!isBatterAllowedInput) return;
            isBatterAllowedInput = false;
            StartSwing();
        }
    }
    
    public void PlayerOneAlternatePitchInput(InputAction.CallbackContext context)
    {
        if (!context.performed || InputsAreLocked()) return;

        PlayerData data = FindPlayerData();
        if (data == null) return;

        if (data.PlayerOneIsPitching)
        {
            if (!isPitcherAllowedInput) return;
            isPitcherAllowedInput = false;
            StartAltPitch();
        }
    }
    
    // can eventually take a parameter for the input type (ex. pressing j vs k correlates to pattern 1 vs 2)
    // from the player to determine which beat pattern should be returned
    private int[] determinePitcherBeatPattern(int currentBeat)
    {
        int [] beatPattern = new int[3];
        
        //pattern 1: one beat to pitch, one beat to react
        beatPattern[0] = currentBeat; // windup
        beatPattern[1] = currentBeat + 1; // throw (batter hits here)
        beatPattern[2] = currentBeat + 2; // back to idle
        //beatPattern[3] = currentBeat + 3; //can input again
        
        return beatPattern;
    }
    
    private int[] determinePitcherLongWindupBeatPattern(int currentBeat)
    {
        int [] beatPattern = new int[4];
        
        //pattern 1: one beat to pitch, one beat to react
        beatPattern[0] = currentBeat; // windup
        beatPattern[1] = currentBeat + 1; // stay wound up
        beatPattern[2] = currentBeat + 2; // throw (batter hits here)
        beatPattern[3] = currentBeat + 3; //can input again
        
        return beatPattern;
    }
    
    // Player two always uses F. Which play F triggers depends on the current half.
    public void PlayerTwoInput(InputAction.CallbackContext context)
    {
        if (!context.performed || InputsAreLocked()) return;

        PlayerData data = FindPlayerData();
        if (data == null) return;

        if (data.PlayerOneIsPitching)
        {
            if (!isBatterAllowedInput) return;
            isBatterAllowedInput = false;
            StartSwing();
        }
        else
        {
            if (!isPitcherAllowedInput) return;
            isPitcherAllowedInput = false;
            StartPitch();
        }
    }
    
    public void PlayerTwoAlternatePitchInput(InputAction.CallbackContext context)
    {
        if (!context.performed || InputsAreLocked()) return;

        PlayerData data = FindPlayerData();
        if (data == null) return;

        if (!data.PlayerOneIsPitching)
        {
            if (!isPitcherAllowedInput) return;
            isPitcherAllowedInput = false;
            StartAltPitch();
        }
    }

    private void StartPitch()
    {
        int currentBeat = accuracySnapper.SnapToClosestBeat(tempoManager.GetSongTime());
        print("intended beat: " + currentBeat);

        beatPattern = determinePitcherBeatPattern(currentBeat);
        targetSwingBeat = beatPattern[1];
        StartCoroutine(AnimatePitch(beatPattern[0], beatPattern[1], beatPattern[2]));
    }
    
    private void StartAltPitch()
    {
        int currentBeat = accuracySnapper.SnapToClosestBeat(tempoManager.GetSongTime());
        print("intended beat: " + currentBeat);

        beatPattern = determinePitcherLongWindupBeatPattern(currentBeat);
        targetSwingBeat = beatPattern[2];
        StartCoroutine(AnimateAltPitch(beatPattern[0], beatPattern[1], beatPattern[2], beatPattern[3]));
    }

    private void StartSwing()
    {
        double inputTime = tempoManager.GetSongTime();
        double targetTime = tempoManager.GetBeatTimeFromStart(targetSwingBeat);
        bool inningEnded = accuracyTracker.DetermineAccuracy(inputTime, targetTime, true);
        isBatterSwinging = true;
        
        if (inningEnded) return;

        int currentBeat = accuracySnapper.SnapToClosestBeat(inputTime);
        Batter.ChangeToDoneSwingingSprite();
        StartCoroutine(AnimateSwing(currentBeat, currentBeat + 1));
    }

    private PlayerData FindPlayerData()
    {
        return FindFirstObjectByType<PlayerData>();
    }
    
    private IEnumerator AnimatePitch(int windupBeat, int throwBeat, int idleBeat)
    {
        yield return WaitUntilBeat(windupBeat);
        Pitcher.ChangeToWindupSprite(); // pitcher: windup
        AudioManager.Instance.PlayPitcherSoundEffect(pitcherWindupClip);

        yield return WaitUntilBeat(throwBeat);
        Pitcher.ChangeToThrowingSprite(); // pitcher: throw
        AudioManager.Instance.PlayPitcherSoundEffect(pitcherThrowClip);
        
        Ball.Appear();

        yield return new WaitForSeconds(0.05f);

        Ball.Vanish();

        yield return WaitUntilBeat(idleBeat);
        Pitcher.ChangeToIdleSprite(); // pitcher: back to idle
        
        //yield return WaitUntilBeat(inputAllowedBeat);
        isPitcherAllowedInput = true;

        if (!isBatterSwinging)
        {
            //input time is redundant here, only checking to see if batter swung
            accuracyTracker.DetermineAccuracy(0,0, false);
        }
    }
    
    private IEnumerator AnimateAltPitch(int windupBeat, int stayWoundBeat, int throwBeat, int idleBeat)
    {
        yield return WaitUntilBeat(windupBeat);
        Pitcher.ChangeToLongWindupSprite(); // pitcher: windup
        AudioManager.Instance.PlayPitcherSoundEffect(pitcherLongWindupClip);
        
        yield return WaitUntilBeat(stayWoundBeat); //wait a beat

        yield return WaitUntilBeat(throwBeat);
        Pitcher.ChangeToThrowingSprite(); // pitcher: throw
        AudioManager.Instance.PlayPitcherSoundEffect(pitcherThrowClip);
        
        Ball.Appear();

        yield return new WaitForSeconds(0.05f);

        Ball.Vanish();

        yield return WaitUntilBeat(idleBeat);
        Pitcher.ChangeToIdleSprite(); // pitcher: back to idle
        
        //yield return WaitUntilBeat(inputAllowedBeat);
        isPitcherAllowedInput = true;

        if (!isBatterSwinging)
        {
            //input time is redundant here, only checking to see if batter swung
            accuracyTracker.DetermineAccuracy(0,0, false);
        }
    }
    
    private IEnumerator WaitUntilBeat(int beat)
    {
        double targetTime = tempoManager.GetBeatTime(beat);

        while (AudioSettings.dspTime < targetTime) yield return null;
    }

    IEnumerator AnimateSwing(int swingBeat, int backToIdleBeat)
    {
        yield return WaitUntilBeat(swingBeat);
        Batter.ChangeToSwingingSprite();
        yield return new WaitForSeconds(0.1f);
        Batter.ChangeToDoneSwingingSprite(); // batter: swing
        
        yield return WaitUntilBeat(backToIdleBeat);
        Batter.ChangeToIdleSprite(); // batter: back to idle
        
        //yield return WaitUntilBeat(inputAllowedBeat);
        isBatterAllowedInput = true;
        isBatterSwinging = false;
    }

    private bool InputsAreLocked()
    {
        // locks inputs until after the countdown
        return GameManager.Instance == null || !(GameManager.Instance.CurrentState is PlayingGameState);
    }
}
