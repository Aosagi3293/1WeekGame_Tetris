using UnityEngine;

public enum GameState
{
    None,
    Start,
    Play,
    Result
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    public GameState currentState = GameState.None;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ChangeState(GameState.Start);
    }

    // ゲームの状態を変更するメソット
    public void ChangeState(GameState newState)
    {
        currentState = newState;

        if(newState == GameState.Start) Debug.Log("Game Start");
        if(newState == GameState.Play) Debug.Log("Game Play");
        if(newState == GameState.Result) Debug.Log("Game Over");
    }
}

