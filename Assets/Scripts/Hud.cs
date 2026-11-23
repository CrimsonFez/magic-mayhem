using UnityEngine;
using UnityEngine.UIElements;
using PurrNet;
using System.Threading.Tasks;

[RequireComponent(typeof(UIDocument))]
public class Hud : NetworkBehaviour
{
    private PlayerSession _playerSession;
    private PlayerSession playerSession
    {
        get
        {
            if (_playerSession == null)
            {
                PlayerSession.TryGetLocal(out _playerSession);
            }
            return _playerSession;
        }
    }
    
    private Label countdown;
    private Label kills;
    private Label deaths;

    private Label message;

    private Label health;

    private Label ammo;
    
    protected override void OnSpawned()
    {
        base.OnSpawned();
        enabled = isOwner;
        if (!isOwner) return;
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.Clear();

        countdown = new Label
        {
            style =
            {
                color = Color.purple,
                fontSize = 24
            },
            pickingMode = PickingMode.Ignore
        };

        var k = new Label
        {
            style = { color = Color.purple, fontSize = 24},
            pickingMode = PickingMode.Ignore,
            text = "Kills"
        };

        kills = new Label
        {
            style = { color = Color.purple, fontSize = 24},
            pickingMode = PickingMode.Ignore,
        };

        var kDiv = new VisualElement
        {
            style={flexDirection = FlexDirection.Row}
        };
        kDiv.Add(k);
        kDiv.Add(kills);

        var d = new Label
        {
            style = { color = Color.purple, fontSize = 24},
            pickingMode = PickingMode.Ignore,
            text = "Deaths"
        };
        deaths = new Label
        {
            style = {color=Color.purple, fontSize =24},
            pickingMode=PickingMode.Ignore
        };
        var dDiv = new VisualElement
        {
            style={flexDirection = FlexDirection.Row}
        };
        dDiv.Add(d);
        dDiv.Add(deaths);

        var matchDiv = new VisualElement
        {
            style = { position = Position.Absolute, left = 24, top = 24},
            pickingMode = PickingMode.Ignore
        };
        matchDiv.Add(countdown);
        matchDiv.Add(kDiv);
        matchDiv.Add(dDiv);
        root.Add(matchDiv);

        message = new Label
        {
            style =
            {
                color = Color.purple,
                fontSize = 69,
                position = Position.Absolute,
                top = 0, left = 0, right = 0, bottom = 0,
                unityTextAlign = TextAnchor.MiddleCenter
            },
            pickingMode = PickingMode.Ignore
        };
        root.Add(message);

        var bottomRightDiv = new VisualElement{style={right=24,bottom=24,position=Position.Absolute}};

        health = new Label
        {
            style =
            {
                color = Color.darkRed,
                fontSize = 24,
            },
        };

        ammo = new Label
        {
            style =
            {
                color = Color.softYellow,
                fontSize = 24,
            }
        };
        bottomRightDiv.Add(ammo);
        bottomRightDiv.Add(health);
        root.Add(bottomRightDiv);

        UpdateCountdown(MatchManager.Main.Countdown.value);
        UpdateDeaths(playerSession.Deaths);
        UpdateKills(playerSession.Kills);

        MatchManager.Main.Countdown.onChanged += UpdateCountdown;
        MatchManager.Main.MatchEnded.AddListener(MatchEndedMessage);
        LocalEventBus.HealthChanged += UpdateHealth;
        LocalEventBus.AmmoChanged += UpdateAmmo;
        LocalEventBus.PlayerDied += HandlePlayerDied;
        LocalEventBus.PlayerSpawned += HandlePlayerSpawned;
        playerSession.DeathsChanged += UpdateDeaths;
        playerSession.KillsChanged += UpdateKills;
    }

    protected override void OnDespawned()
    {
        base.OnDespawned();
        if (!isOwner) return;
        MatchManager.Main.Countdown.onChanged -= UpdateCountdown;
        MatchManager.Main.MatchEnded.RemoveListener(MatchEndedMessage);
        LocalEventBus.HealthChanged -= UpdateHealth;
        LocalEventBus.AmmoChanged -= UpdateAmmo;
        LocalEventBus.PlayerDied -= HandlePlayerDied;
        LocalEventBus.PlayerSpawned -= HandlePlayerSpawned;
        playerSession.DeathsChanged -= UpdateDeaths;
        playerSession.KillsChanged -= UpdateKills;
    }

    void UpdateCountdown(int seconds)
    {
        countdown.text = seconds.ToString();
    }

    void MatchEndedMessage()
    {
        message.text = "game over";
    }

    void UpdateHealth(int value)
    {
        health.text = value.ToString();
    }

    void UpdateKills(int value)
    {
        kills.text = value.ToString();
    }

    void UpdateDeaths(int value)
    {
        deaths.text = value.ToString();
    }

    void UpdateAmmo(int value)
    {
        ammo.text = value.ToString();
    }

    async void HandlePlayerSpawned()
    {
        message.text = "get out there and kill, kill, kill!";
        await Awaitable.WaitForSecondsAsync(3f);
        message.text = "";
    }

    void HandlePlayerDied()
    {
        message.text = "you died";
    }
}