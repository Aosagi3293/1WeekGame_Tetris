using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance {get; private set;}

    [SerializeField] private GameObject startUI;
    [SerializeField] private GameObject playUI;
    [SerializeField] private GameObject resultUI;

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

    // スタート画面のセッティング
    public void StartUISetting()
    {
        IsSetActiveStartUI(true);
        IsSetActivePlayUI(false);
        IsSetActiveResultUI(false);
    }

    // プレイ画面のセッティング
    public void PlayUISetting()
    {
        IsSetActiveStartUI(false);
        IsSetActivePlayUI(true);
        IsSetActiveResultUI(false);
    }

    // リザルト画面のセッティング
    public void ResultUISetting()
    {
        IsSetActiveStartUI(false);
        IsSetActivePlayUI(false);
        IsSetActiveResultUI(true);
        ResultUI.Instance.UpdateScore();
    }
    
    // スタート画面の表示/非表示を切り替えるメソッド
    private void IsSetActiveStartUI(bool isActive)
    {
        startUI.SetActive(isActive);
    }

    // プレイ画面の表示/非表示を切り替えるメソッド
    
    private void IsSetActivePlayUI(bool isActive)
    {
        playUI.SetActive(isActive);
    }

    // リザルト画面の表示/非表示を切り替えるメソッド
    private void IsSetActiveResultUI(bool isActive)
    {
        resultUI.SetActive(isActive);
    }
}
