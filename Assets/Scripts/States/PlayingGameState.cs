using UnityEngine;

public class PlayingGameState : GameState
{
    public PlayingGameState(GameManager manager) : base(manager) { }

    public override void OnMyStateEntered()
    {
        // Music and metronome start together when the shared count-in begins.
    }
}
