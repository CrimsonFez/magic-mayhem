using UnityEngine;
using UnityEngine.UIElements;
using PurrNet;

[RequireComponent(typeof(UIDocument))]
public class LobbyUI : MonoBehaviour
{
    [SerializeField] private LobbyManager lobbyManager;

    Label countLabel;
    Button readyButton;

    Label countdownLabel;

    // create the ui elements
    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.Clear();

        countLabel = new Label
        {
            style =
            {
                color = Color.white,
                fontSize = 24
            }
        };

        // button can call a method when clicked
        // we make an anonymous function to toggle the ready state
        readyButton = new Button(
            () => { lobbyManager.Ready = !lobbyManager.Ready; }
        )
        {
            style = { height = 40, width = 200 }
        };

        var box = new VisualElement
        {
            style = { position = Position.Absolute, left = 24, bottom = 24}
        };
        box.Add(countLabel);
        box.Add(readyButton);
        root.Add(box);

        countdownLabel = new Label
        {
            style = {
                color = Color.purple,
                fontSize = 96,
                position = Position.Absolute,
                top = 0, left = 0, right = 0, bottom = 0,
                display = DisplayStyle.None,
                unityTextAlign = TextAnchor.MiddleCenter
            },
            pickingMode = PickingMode.Ignore
        };
        root.Add(countdownLabel);

        lobbyManager.ReadyChanged += RefreshReady;
        lobbyManager.CountdownChanged += RefreshCountdown;

        RefreshReady();
        RefreshCountdown(lobbyManager.Countdown);
    }

    void OnDisable()
    {
        lobbyManager.ReadyChanged -= RefreshReady;
        lobbyManager.CountdownChanged -= RefreshCountdown;
    }

    // update ui elements
    void RefreshReady()
    {
        countLabel.text = $"{lobbyManager.ReadyCount}/{lobbyManager.PlayerCount} players ready";
        readyButton.text = lobbyManager.Ready ? "Ready Down" : "Ready Up";
    }

    void RefreshCountdown(int secondsLeft)
    {
        if (secondsLeft > 0)
        {
            countdownLabel.style.display = DisplayStyle.Flex;
            countdownLabel.text = secondsLeft.ToString();
        }
        else
        {
            countdownLabel.text = "";
            countdownLabel.style.display = DisplayStyle.None;
        }
    }
}