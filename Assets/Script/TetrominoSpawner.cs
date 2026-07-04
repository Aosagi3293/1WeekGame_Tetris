using UnityEngine;
using System.Collections.Generic;

public enum TetrominoType
{
    I, O, T, S, Z, J, L
}

public static class TetrominoData
{
    public static readonly Dictionary<TetrominoType, Vector2Int[]> Shapes =
        new Dictionary<TetrominoType, Vector2Int[]>
        {
            { TetrominoType.I, new []{
                new Vector2Int(-1, 0), new Vector2Int(0, 0),
                new Vector2Int(1, 0), new Vector2Int(2, 0),
            }},
            { TetrominoType.O, new []{
                new Vector2Int(0, 0), new Vector2Int(1, 0),
                new Vector2Int(0, 1), new Vector2Int(1, 1),
            }},
            { TetrominoType.T, new []{
                new Vector2Int(-1, 0), new Vector2Int(0, 0),
                new Vector2Int(0, 1), new Vector2Int(1, 0),
            }},
            { TetrominoType.S, new []{
                new Vector2Int(-1, 0), new Vector2Int(0, 0),
                new Vector2Int(0, 1), new Vector2Int(1, 1),
            }},
            { TetrominoType.Z, new []{
                new Vector2Int(-1, 1), new Vector2Int(0, 1),
                new Vector2Int(0, 0), new Vector2Int(1, 0),
            }},
            { TetrominoType.J, new []{
                new Vector2Int(-1, 1), new Vector2Int(-1, 0),
                new Vector2Int(0, 0), new Vector2Int(1, 0),
            }},
            { TetrominoType.L, new []{
                new Vector2Int(-1, 0), new Vector2Int(0, 0),
                new Vector2Int(1, 0), new Vector2Int(1, 1),
            }},
        };
}

public class TetrominoSpawner : MonoBehaviour
{
    public static TetrominoSpawner Instance;

    public GameObject blockPrefab;

    private float tileSize;

    [SerializeField] private TetrominoType type;

    private List<GameObject> tetrominos = new List<GameObject>();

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
        tileSize = GameSettings.Instance.TileSize;
    }

    // すべてのテトリミノを削除
    public void ClearTetrominos()
    {
        foreach(var tetromino in tetrominos)
        {
            Destroy(tetromino);
        }

        tetrominos.Clear();
    }

    // ブロックの生成
    public void Spawn()
    {
        if(GameManager.Instance.currentState != GameState.Play) return;

        // タイプの決定と形状データの取得
        type = (TetrominoType)Random.Range(0, 7);
        Vector2Int[] shape = TetrominoData.Shapes[type];

        // 生成不可の場合はゲームオーバー処理
        if(!CanSpawn(shape)) 
        {
            GameManager.Instance.ChangeState(GameState.Result);
            return;
        }

        // 空の親オブジェクトを生成し、先に初期位置へ配置
        GameObject parent = new GameObject("Tetromino");
        parent.transform.position = MapManager.Instance.GetWorldPosition(5, 18);
        tetrominos.Add(parent);

        // コントローラーの追加とデータのディープコピー
        TetrominoController controller = parent.AddComponent<TetrominoController>();
        controller.cells = (Vector2Int[])shape.Clone();

        // 子オブジェクトを生成して配置
        foreach(var pos in shape)
        {
            GameObject block = Instantiate(blockPrefab, parent.transform);
            block.transform.localPosition = new Vector3(pos.x * tileSize, pos.y * tileSize, 0);
            block.transform.localScale = Vector3.one * tileSize;
        }
    }

    // 生成可能かの判定
    private bool CanSpawn(Vector2Int[] shape)
    {
        // 生成位置の座標をグリッド座標に変換し、既に埋まっていたら生成不可
        foreach(var pos in shape)
        {
            Vector2Int gridPos = new Vector2Int(pos.x + 5, pos.y + 18);

            CellData cell = MapManager.Instance.GetCell(gridPos.x, gridPos.y);

            if(cell.isFilled)
            {
                return false;
            }
        }

        return true;
    }
}
