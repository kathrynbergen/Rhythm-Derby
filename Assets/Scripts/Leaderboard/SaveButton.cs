using UnityEngine;

public class SaveButton : MonoBehaviour
{
    [SerializeField] private InGameTextInput p2TextInput;

    public void OnP2SaveButtonClicked()
    {
        // check for invalid inputs
        if (p2TextInput == null)
        {
            Debug.LogError("text Input is null");
            return;
        }
        
        string playerName = p2TextInput.GetText();
        
        if (string.IsNullOrWhiteSpace(playerName))
        {
            Debug.LogWarning("name is invalid");
            return;
        }

        // get player's data to save
        PlayerData playerData = FindFirstObjectByType<PlayerData>();
        if (playerData == null)
        {
            Debug.LogError("PlayerData not found");
            return;
        }

        // save entry
        LeaderboardJson.AddEntry(playerName, playerData.GetPlayerTwoHighestCombo(), playerData.GetPlayerTwoAccuracyPercent());
        Debug.Log("saved to: " + LeaderboardJson.FilePath);
    }
}
