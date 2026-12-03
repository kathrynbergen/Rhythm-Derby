using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class MainMenuButtons : MonoBehaviour
{
    [SerializeField] private LevelData testLevelData;
    
    [SerializeField] private Canvas mainMenuCanvas;
    [SerializeField] private Canvas inningSelectionCanvas;

    private GameObject leaderboardPanel;
    private TMP_Text leaderboardNamesText;
    private TMP_Text leaderboardAccuracyText;
    private TMP_Text leaderboardComboText;

    private void Awake()
    {
        leaderboardPanel = GameObject.Find("Leaderboard-Panel");
        leaderboardNamesText = FindLeaderboardText("LeaderboardName-Text");
        leaderboardAccuracyText = FindLeaderboardText("LeaderboardAccuracy-Text");
        leaderboardComboText = FindLeaderboardText("LeaderboardCombo-Text");

        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
        else Debug.LogError("Leaderboard-Panel not found");
    }

    public void OnClickStartGame()
    {
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
        // hide menu canvas
        mainMenuCanvas.enabled = false;
        // show selection canvas
        inningSelectionCanvas.enabled = true;
    }
    
    public void OnBackButtonClick()
    {
        AudioManager.Instance.PlayBackButtonSoundEffect();
        // hide selection canvas
        mainMenuCanvas.enabled = true;
        // show menu canvas
        inningSelectionCanvas.enabled = false;
    }
    public void OnClickStartOneInningGame()
    {
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
        GameManager.Instance.SetInningsToPlay(1);
        StartLevel(testLevelData); // passes in the song that is played
    }

    public void OnClickStartTwoInningsGame()
    {
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
        GameManager.Instance.SetInningsToPlay(2);
        StartLevel(testLevelData);
    }

    public void OnClickStartThreeInningsGame()
    {
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
        GameManager.Instance.SetInningsToPlay(3);
        StartLevel(testLevelData);
    }
    private void StartLevel(LevelData levelData)
    {
        GameManager.Instance.RequestLevelStart(levelData);
    }
    
    public void OnClickLeaderboard()
    {
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
        if (leaderboardPanel == null)
        {
            Debug.LogError("Cannot show leaderboard: Leaderboard-Panel was not found.");
            return;
        }

        PopulateLeaderboard();
        leaderboardPanel.SetActive(true);
    }

    public void OnClickBackLeaderboard()
    {
        AudioManager.Instance.PlayBackButtonSoundEffect();
        if (leaderboardPanel == null)
        {
            Debug.LogError("Cannot hide leaderboard: Leaderboard-Panel was not found.");
            return;
        }
        
        leaderboardPanel.SetActive(false);
    }

    private void PopulateLeaderboard()
    {
        List<LeaderboardJson.Entry> entries = LeaderboardJson.ReadEntries();
        entries.Sort((left, right) => right.accuracy.CompareTo(left.accuracy));
        int entriesToShow = Mathf.Min(entries.Count, 10);
        string[] names = new string[entriesToShow];
        string[] accuracies = new string[entriesToShow];
        string[] combos = new string[entriesToShow];

        for (int i = 0; i < entriesToShow; i++)
        {
            LeaderboardJson.Entry entry = entries[i];
            names[i] = entry.playerName;
            accuracies[i] = entry.accuracy.ToString("0.#") + "%";
            combos[i] = entry.highestCombo.ToString();
        }

        SetLeaderboardText(leaderboardNamesText, names, "LeaderboardName-Text");
        SetLeaderboardText(leaderboardAccuracyText, accuracies, "LeaderboardAccuracy-Text");
        SetLeaderboardText(leaderboardComboText, combos, "LeaderboardCombo-Text");
    }

    private static TMP_Text FindLeaderboardText(string objectName)
    {
        GameObject textObject = GameObject.Find(objectName);
        return textObject != null ? textObject.GetComponent<TMP_Text>() : null;
    }

    private static void SetLeaderboardText(TMP_Text textComponent, string[] rows, string objectName)
    {
        if (textComponent == null)
        {
            Debug.LogError(objectName + " text component was not found in the menu scene.");
            return;
        }

        textComponent.text = string.Join("\n", rows);
    }
}
