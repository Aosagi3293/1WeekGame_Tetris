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
        Setting();

        if(newState == GameState.Start) Debug.Log("Game Start");
        if(newState == GameState.Play) Debug.Log("Game Play");
        if(newState == GameState.Result) Debug.Log("Game Result");
    }

    private void Setting()
    {
        switch(currentState)
        {
            case GameState.None:

                break;
            case GameState.Start:
                UIManager.Instance.StartUISetting();

                break;
            case GameState.Play:
                UIManager.Instance.PlayUISetting();
                // マップのリセット
                MapManager.Instance.ResetMap();
                GridManager.Instance.ResetGrid();
                // スコアのリセット
                ScoreManager.Instance.ResetScore();
                // 最初のテトリミノを生成
                TetrominoSpawner.Instance.Spawn();

                break;
            case GameState.Result:
                GridManager.Instance.DestroyGrid();
                TetrominoSpawner.Instance.ClearTetrominos();

                UIManager.Instance.ResultUISetting();

                break;
        }
    }
}

