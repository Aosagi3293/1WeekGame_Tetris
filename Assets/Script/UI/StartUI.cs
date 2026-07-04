using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class StartUI : MonoBehaviour
{
    private Label spaceLabel;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        spaceLabel = root.Q<Label>("SpaceLabel");
    }

    private void Update()
    {
        spaceLabel.style.opacity = 0.5f + Mathf.PingPong(Time.time, 0.5f);

        if(Keyboard.current.spaceKey.wasPressedThisFrame && GameManager.Instance.currentState == GameState.Start)
        {
            GameManager.Instance.ChangeState(GameState.Play);
        }
    }
}
