using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnteringLevelState : GameState
{
    private bool levelSetupComplete;
    private bool loadGameScene;

    public EnteringLevelState(GameManager manager, bool loadGameScene = true) : base(manager)
    {
        this.loadGameScene = loadGameScene;
    }

    public override void OnMyStateEntered()
    {
        if (loadGameScene)
        {
            SceneManager.LoadScene("Game");
            AudioListener.volume = 0;
        }
        else
        {
            StartCountIn();
        }
    }

    public override void OnMyStateExited()
    {
        AudioListener.volume = 1;
        levelSetupComplete = false;
    }

    public void SetupLoadedLevel()
    {
        if (levelSetupComplete) return;

        levelSetupComplete = true;
        PlayerData playerData = Object.FindFirstObjectByType<PlayerData>();
        if (playerData != null) playerData.ResetRun();
        
        PlayerInput playerInput = Object.FindFirstObjectByType<PlayerInput>();

        if (playerInput != null)
        {
            playerInput.InitializeSpriteColors();
        }
        
        StartCountIn();
    }

    private void StartCountIn()
    {
        gameManager.StartCoroutine(CountIntoLevel());
    }

    private IEnumerator CountIntoLevel()
    {
        AudioListener.volume = 1; // fixed music muted during countin

        LevelData levelData = gameManager.CurrentLevelData;
        TempoManager tempoManager = Object.FindFirstObjectByType<TempoManager>();
        if (levelData == null || tempoManager == null || AudioManager.Instance == null)
        {
            Debug.LogError("Cannot start the count-in: level audio or TempoManager is missing.");
            yield break;
        }

        tempoManager.ResetForNewRun();
        tempoManager.UpdateBPM(levelData.BPM);
        double startTime = AudioSettings.dspTime + 0.1;
        AudioManager.Instance.PlayMusic(levelData.Music, startTime);
        tempoManager.StartMetronome(startTime);

        GameUI.StartCountInSequence();
        yield return new WaitForSeconds(3.25f);
        gameManager.ChangeState(gameManager.PlayingState);
    }

}
