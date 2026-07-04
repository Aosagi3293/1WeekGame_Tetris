using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class ResultUI : MonoBehaviour
{
    public static ResultUI Instance {get; private set;}

    private Label scoreLabel;
    private Label spaceLabel;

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
        spaceLabel = root.Q<Label>("SpaceLabel");
    }

    private void Update()
    {
        spaceLabel.style.opacity = 0.5f + Mathf.PingPong(Time.time, 0.5f);

        if(Keyboard.current.spaceKey.wasPressedThisFrame && GameManager.Instance.currentState == GameState.Result)
        {
            GameManager.Instance.ChangeState(GameState.Start);
        }
    }

    public void UpdateScore()
    {
        scoreLabel.text = "Score: " + ScoreManager.Instance.score.ToString();
    }
}
