using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance {get; private set;}

    private int width;
    private int height;
    private float tileSize;

    private float xOffset;
    private float yOffset;

    [SerializeField] private Material lineMaterial;
    [SerializeField] private float lineWidth = 0.03f;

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
        width = GameSettings.Instance.Width;
        height = GameSettings.Instance.Height;
        tileSize = GameSettings.Instance.TileSize;

        xOffset = GameSettings.Instance.XOffset;
        yOffset = GameSettings.Instance.YOffset;

        lineWidth = GameSettings.Instance.lineWidth * tileSize;
    }

    public void DestroyGrid()
    {
        // 既存のラインを削除
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    // グリッドのリセット
    public void ResetGrid()
    {
        CreateVerticalLines();
        CreateHorizontalLines();
    }

    // 縦ライン
    private void CreateVerticalLines()
    {
        // 線の始まりと終わりのY座標をはじめに計算しておく
        float startY = yOffset * tileSize;
        float endY = (height * tileSize) + (yOffset * tileSize);

        for (int i = 0; i < width + 1; i++)
        {
            float xPos = (i * tileSize) + (xOffset * tileSize);
            
            Vector3 start = new Vector3(xPos, startY, 0);
            Vector3 end = new Vector3(xPos, endY, 0);

            CreateLine(start, end);
        }
    }

    // 横ライン
    private void CreateHorizontalLines()
    {
        // 線の始まりと終わりのX座標をはじめに計算しておく
        float startX = xOffset * tileSize;
        float endX = (width * tileSize) + (xOffset * tileSize);

        for (int i = 0; i < height + 1; i++)
        {
            float yPos = (i * tileSize) + (yOffset * tileSize);

            Vector3 start = new Vector3(startX, yPos, 0);
            Vector3 end = new Vector3(endX, yPos, 0);

            CreateLine(start, end);
        }
    }

    // ラインの生成
    private void CreateLine(Vector3 start, Vector3 end)
    {
        // 新しいゲームオブジェクトを作成
        GameObject lineObj = new GameObject("GridLine");
        // このスクリプトと同じオブジェクトの子にする（インスペクターをすっきりさせるため）
        lineObj.transform.SetParent(this.transform);

        // LineRendererコンポーネントを追加
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();

        // 見た目の設定
        lr.material = lineMaterial;
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        
        // 2D（テトリス）で手前に描画されるようにZ軸の並び順を調整（必要に応じて）
        lr.sortingOrder = 1; 

        // 座標の設定
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
    }
}
