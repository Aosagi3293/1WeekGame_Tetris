using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance {get; private set;}

    [SerializeField] private int width = 10;
    [SerializeField] private int height = 20;
    [SerializeField] private float tileSize = 1f;

    // 生成時の誤差を修正
    [Header("Grid Position Settings")]
    [SerializeField] private float xOffset = -0.5f;
    [SerializeField] private float yOffset = -0.5f;

    public int Width => width;
    public int Height => height;
    
    public float TileSize => tileSize;
    public float XOffset => xOffset;
    public float YOffset => yOffset;

    [Header("ラインの描画幅設定")]
    [SerializeField] public float lineWidth = 0.03f;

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

}
