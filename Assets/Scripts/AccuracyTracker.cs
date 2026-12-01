using System;
using UnityEngine;

// Determines player scoring (how close were they to the intended beat?)
public class AccuracyTracker : MonoBehaviour
{
    [SerializeField] private PopupManager popup;
    
    // consideration for future: should they change based on BPM? if so, how significantly?
    // times are in seconds 
    private double goodHitInterval = 0.20; 
    private double greatHitInterval = 0.10;

    [SerializeField] private CrowdAnimate crowd;
    [SerializeField] private PlayerData playerData;
    public bool DetermineAccuracy(double inputTime, double targetBeatTime, bool batterSwinging)
    {
        // determine how far they were to the intended beat
        double timeToIntendedBeat = Math.Abs(inputTime - targetBeatTime);
        
        // give a rating based on how far they were
        Accuracy accuracy;

        if (!batterSwinging)
        {
            accuracy = Accuracy.Strike;
        }
        else if (timeToIntendedBeat < greatHitInterval)
        {
            accuracy = Accuracy.HomeRun;
            crowd.StartWave();
            
        } else if (timeToIntendedBeat < goodHitInterval)
        {
            accuracy = Accuracy.Single;
        } 
        else // miss
        {
            accuracy = Accuracy.Strike;
        }

        // update pitcher/batter data
        playerData.UpdateAccuracy(accuracy);
        popup.AccuracyPopup(accuracy);

        if (playerData.GetPlayerMissCount() >= 3)
        {
            print("3 strikes!");
            GameManager.Instance.ChangeState(new EndGameState(GameManager.Instance));
            return true;
        }

        return false;
    }
    
}
