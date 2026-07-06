using UnityEngine;
using UnityEngine.UIElements;

public class PlayUI : MonoBehaviour
{
    public static PlayUI Instance {get; private set;}

    private Label scoreLabel;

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

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        scoreLabel = root.Q<Label>("ScoreLabel");
    }

    public void UpdateScore()
    {
        scoreLabel.text = "Score: " + ScoreManager.Instance.score.ToString();
    }
}
