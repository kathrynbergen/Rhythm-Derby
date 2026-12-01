using System;
using UnityEngine;

// Determines player scoring (how close were they to the intended beat?)
public class AccuracyTracker : MonoBehaviour
{
    [SerializeField] private PopupManager popup;
    
    // consideration for future: should they change based on BPM? if so, how significantly?
    // times are in seconds 
    private double goodHitInterval = 0.18; 
    private double greatHitInterval = 0.08;

    [SerializeField] private CrowdAnimate crowd;
    [SerializeField] private PlayerData playerData;
    [SerializeField] private AudioClip strikeSound;
    [SerializeField] private AudioClip singleSound;
    [SerializeField] private AudioClip homeRunSound;
    public bool DetermineAccuracy(double inputTime, double targetBeatTime)
    {
        // determine how far they were to the intended beat
        double timeToIntendedBeat = Math.Abs(inputTime - targetBeatTime);
        
        // give a rating based on how far they were
        Accuracy accuracy;

        if (timeToIntendedBeat < greatHitInterval)
        {
            accuracy = Accuracy.HomeRun;
            crowd.StartWave();
            
        } else if (timeToIntendedBeat < goodHitInterval)
        {
            accuracy = Accuracy.Single;
        } else // miss
        {
            accuracy = Accuracy.Strike;
        }

        // update pitcher/batter data
        playerData.UpdateAccuracy(accuracy);
        popup.AccuracyPopup(accuracy);
        TriggerSFX(accuracy);

        if (playerData.GetPlayerMissCount() >= 3)
        {
            print("3 strikes!");
            GameManager.Instance.ChangeState(new EndGameState(GameManager.Instance));
            return true;
        }

        return false;
    }

    private void TriggerSFX(Accuracy accuracy)
    {
        if (AudioManager.Instance == null) return;

        AudioClip sound;
        switch (accuracy)
        {
            case Accuracy.Strike:
                sound = strikeSound;
                break;
            case Accuracy.Single:
                sound = singleSound;
                break;
            case Accuracy.HomeRun:
                sound = homeRunSound;
                break;
            default:
                print("unrecognized accuracy");
                return;
        }

        AudioManager.Instance.PlaySoundEffect(sound);
    }
    
}
