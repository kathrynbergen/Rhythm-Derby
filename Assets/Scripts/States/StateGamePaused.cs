using UnityEngine;
using UnityEngine.InputSystem;

public class StateGamePaused : GameState
{
    private UnityEngine.InputSystem.PlayerInput playerInput;
    private Canvas pauseScreenCanvas;

    public StateGamePaused(GameManager manager) : base(manager) { }

    public override void OnMyStateEntered()
    {
        pauseScreenCanvas = FindPauseScreenCanvas();
        playerInput = Object.FindFirstObjectByType<UnityEngine.InputSystem.PlayerInput>();

        if (pauseScreenCanvas != null) pauseScreenCanvas.enabled = true; // show pause buttons
        SetGameplayInputsEnabled(false); // disables pitcher/batter inputs

        Time.timeScale = 0; // freeze time
        AudioListener.pause = true; // pauses all audio
    }

    public override void OnMyStateExited()
    {
        if (pauseScreenCanvas != null) pauseScreenCanvas.enabled = false; // hide pause buttons
        SetGameplayInputsEnabled(true); // enable pitcher/batter inputs
        
        pauseScreenCanvas = null;
        playerInput = null;

        Time.timeScale = 1; // continue time
        AudioListener.pause = false; //unpauses all audio
    }

    private static Canvas FindPauseScreenCanvas()
    {
        foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (canvas.name == "PauseScreen-Canvas")
                return canvas;
        }

        Debug.LogError("PauseScreen-Canvas was not found in the loaded scene.");
        return null;
    }

    private void SetGameplayInputsEnabled(bool enabled)
    {
        if (playerInput == null || playerInput.currentActionMap == null)
            return;

        // disables/enables pitch & swing inputs
        SetActionEnabled("Pitch", enabled);
        SetActionEnabled("Swing", enabled);
    }

    private void SetActionEnabled(string actionName, bool enabled)
    {
        InputAction action = playerInput.currentActionMap.FindAction(actionName);
        if (action == null)
            return;

        if (enabled)
            action.Enable();
        else
            action.Disable();
    }
}
