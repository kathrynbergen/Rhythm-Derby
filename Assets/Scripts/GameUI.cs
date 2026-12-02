using TMPro;
using UnityEngine;

public static class GameUI
{
    private static PopUpSequences popUpSequencesInstance;
    private static PopUpSequences GetPopUpSequences()
    {
        if (popUpSequencesInstance == null) popUpSequencesInstance = Object.FindAnyObjectByType<PopUpSequences>();
        return popUpSequencesInstance;
    }
    
    public static void UpdateComboDisplay(bool batter, int combo)
    {
        string objectName = batter ? "BatterCombo-Text" : "PitcherCombo-Text";
        TMP_Text text = FindText(objectName);
        if (text != null)
        {
            text.text = $"Combo: {combo}";
        }
    }
    
    public static void AccuracyPopup(Accuracy accuracy)
    {
        PopUpSequences sequences = GetPopUpSequences();
        TMP_Text PopupText = null;
        
        switch (accuracy)
        {
            case Accuracy.HomeRun:
                PopupText = FindText("HomeRun-Text");
                break;
            case Accuracy.Strike:
                PopupText = FindText("StrikeNotif-Text");
                break;
            case Accuracy.Single:
                //NO TEXT WHEN YOU GET A REGULAR HIT. CHANGE THIS IF YOU WANT IG. UNCOMMENT NEXT LINE TO DO SO AND IT WORKS
                //PopupText = FindText("Hit-Text");
                break;
            default:
                Debug.Log("Unknown accuracy, can't create popup for accuracy "+accuracy);
                break;
        }
        
        if (PopupText != null)
        {
            sequences.StartPopUpSequence(PopupText);
        }
    }

    public static void StartCountInSequence()
    {
        PopUpSequences sequences = GetPopUpSequences();
        if (sequences != null) sequences.StartCountInSequence();
        else Debug.LogError("cannot display the count-in");
    }

    public static void UpdateInningDisplay(int inning)
    {
        TMP_Text text = FindText("CurrentInning-Text");
        if (text != null)
        {
            if (inning == 1) text.text = $"{inning}st Inning";
            else if (inning == 2) text.text = $"{inning}nd Inning";
            else if (inning == 3) text.text = $"{inning}rd Inning";
            else text.text = $"{inning}th Inning";
        }
    }

    public static void UpdateStrikesDisplay(int strikes)
    {
        TMP_Text text = FindText("Strikes-Text");
        if (text != null)
        {
            text.text = $"Strikes: {strikes}";
        }
    }

    public static void UpdateBatterAccuracyDisplay(int accuracyPercent)
    {
        TMP_Text text = FindText("BatterAccuracy-Text");
        if (text != null)
        {
            text.text = $"Accuracy: {accuracyPercent}%";
        }
    }

    public static void UpdateRoleAccuracyDisplays(bool playerOneIsPitching, int playerOneAccuracyPercent, int playerTwoAccuracyPercent)
    {
        int batterAccuracy = playerOneIsPitching ? playerTwoAccuracyPercent : playerOneAccuracyPercent; // batteraccuracy is player2accuracy if player1ispitching, else player1acc
        int pitcherAccuracy = playerOneIsPitching ? playerOneAccuracyPercent : playerTwoAccuracyPercent;
        TMP_Text batterText = FindText("BatterAccuracy-Text");
        TMP_Text pitcherText = FindText("PitcherAccuracy-Text");
        
        if (batterText != null) batterText.text = $"Accuracy: {batterAccuracy}%";
        if (pitcherText != null) pitcherText.text = $"Accuracy: {pitcherAccuracy}%";
    }

    public static void UpdateRoleComboDisplays(bool playerOneIsPitching, int playerOneCombo, int playerTwoCombo)
    {
        UpdateComboDisplay(true, playerOneIsPitching ? playerTwoCombo : playerOneCombo);
        UpdateComboDisplay(false, playerOneIsPitching ? playerOneCombo : playerTwoCombo);
    }


    public static void ShowFinalResults(int playerOneAccuracyPercent, int playerTwoAccuracyPercent, int playerOneHighestCombo, int playerTwoHighestCombo, bool playerOneHasHigherAccuracy, bool tied)
    {
        TMP_Text winnerText = FindText("Winner-Text");
        if (winnerText != null)
        {
            winnerText.text = tied ? "It's a tie!" : playerOneHasHigherAccuracy ? "Player One Wins!" : "Player Two Wins!";
        }

        TMP_Text playerOneText = FindText("PlayerOneFinalAccuracy-Text");
        if (playerOneText != null) playerOneText.text = $"Accuracy: {playerOneAccuracyPercent}%";

        TMP_Text playerTwoText = FindText("PlayerTwoFinalAccuracy-Text");
        if (playerTwoText != null) playerTwoText.text = $"Accuracy: {playerTwoAccuracyPercent}%";

        TMP_Text playerOneComboText = FindText("PlayerOneFinalCombo-Text");
        if (playerOneComboText != null) playerOneComboText.text = $"Highest Combo: {playerOneHighestCombo}";

        TMP_Text playerTwoComboText = FindText("PlayerTwoFinalCombo-Text");
        if (playerTwoComboText != null) playerTwoComboText.text = $"Highest Combo: {playerTwoHighestCombo}";
    }

    private static TMP_Text FindText(string objectName)
    {
        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (text.gameObject.name == objectName) return text;
        }

        return null;
    }

}
