using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set;}

    [SerializeField] private Camera mainCamera;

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
        float width = GameSettings.Instance.Width;
        float height = GameSettings.Instance.Height;
        float tileSize = GameSettings.Instance.TileSize;

        mainCamera.transform.position = new Vector3(
            (width * tileSize) / 2f - tileSize / 2f, 
            (height * tileSize) / 2f + tileSize, 
            -10f
            );
    }
}
