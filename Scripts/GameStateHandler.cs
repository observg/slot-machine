using UnityEngine;

public class GameStateHandler : MonoBehaviour
{
    public enum GameState
    {
        Ready,
        Spinning
    }

    [SerializeField] private GameState currentState = GameState.Ready;

    public bool CanSpin
    {
        get
        {
            return currentState == GameState.Ready;
        }
    }

    public void SetState(GameState newState)
    {
        currentState = newState;
    }
}
