using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScreenButton : MonoBehaviour
{
    public Canvas PauseScreenCanvas;
    
    void Start()
    {
        PauseScreenCanvas.enabled = false;
    }

    public void OnClickResumeButton()
    {
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
        GameManager.Instance.ChangeState(GameManager.Instance.PlayingState);
    }

    public void OnClickRestartGame()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null || gameManager.CurrentLevelData == null)
        {
            AudioManager.Instance.PlayBackButtonSoundEffect();
            print("failed to restart");
            return;
        }

        if (AudioManager.Instance != null) AudioManager.Instance.StopMusic(); // pause music

        // reset inputfields
        Canvas endGameCanvas = FindCanvas("EndGame-Canvas");
        if (endGameCanvas != null)
        {
            foreach (TMP_InputField inputField in endGameCanvas.GetComponentsInChildren<TMP_InputField>(true)) inputField.text = string.Empty;
        }

        // confirm sound effect
        AudioManager.Instance.PlayConfirmButtonSoundEffect();
        // start new level
        gameManager.RequestLevelStart(gameManager.CurrentLevelData);
    }

    public void OnClickReturnToMenuButton()
    {
        AudioManager.Instance.PlayBackButtonSoundEffect();
        if (AudioManager.Instance!=null) AudioManager.Instance.StopMusic(); // pause music
        if (GameManager.Instance!=null) GameManager.Instance.ChangeState(GameManager.Instance.PlayingState);

        SceneManager.LoadScene("Menu"); // main menu
    }

    private static Canvas FindCanvas(string canvasName)
    {
        foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (canvas.name == canvasName)
                return canvas;
        }

        return null;
    }
}
