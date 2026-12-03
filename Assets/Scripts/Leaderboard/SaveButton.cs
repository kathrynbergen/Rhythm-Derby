using UnityEngine;

public class SaveButton : MonoBehaviour
{
    [SerializeField] private InGameTextInput p2TextInput;
    [SerializeField] private InGameTextInput p1TextInput;

    public void OnP2SaveButtonClicked()
    {
        // check for invalid inputs
        if (p2TextInput == null)
        {
            AudioManager.Instance.PlayBackButtonSoundEffect();
            print("text Input is null");
            return;
        }
        
        string playerName = p2TextInput.GetText();
        
        if (string.IsNullOrWhiteSpace(playerName))
        {
            AudioManager.Instance.PlayBackButtonSoundEffect();
            print("name is invalid");
            return;
        }

        // get player's data to save
        PlayerData playerData = FindFirstObjectByType<PlayerData>();
        if (playerData == null)
        {
            AudioManager.Instance.PlayBackButtonSoundEffect();
            print("PlayerData not found");
            return;
        }

        // save entry
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
        LeaderboardJson.AddEntry(playerName, playerData.GetPlayerTwoHighestCombo(), playerData.GetPlayerTwoAccuracyPercent());
        print("saved to: " + LeaderboardJson.FilePath);
    }
    public void OnP1SaveButtonClicked()
    {
        // check for invalid inputs
        if (p1TextInput == null)
        {
            Debug.LogError("text Input is null");
            AudioManager.Instance.PlayBackButtonSoundEffect();
            return;
        }
        
        string playerName = p1TextInput.GetText();
        
        if (string.IsNullOrWhiteSpace(playerName))
        {
            AudioManager.Instance.PlayBackButtonSoundEffect();
            print("name is invalid");
            return;
        }

        // get player's data to save
        PlayerData playerData = FindFirstObjectByType<PlayerData>();
        if (playerData == null)
        {
            AudioManager.Instance.PlayBackButtonSoundEffect();
            print("PlayerData not found");
            return;
        }

        // save entry
        LeaderboardJson.AddEntry(playerName, playerData.GetPlayerOneHighestCombo(), playerData.GetPlayerOneAccuracyPercent());
        print("saved to: " + LeaderboardJson.FilePath);
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
    }
}
