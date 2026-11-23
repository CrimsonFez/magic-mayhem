using PurrNet;
using UnityEngine;

public class PlayerSession : PlayerIdentity<PlayerSession>
{    
    [SerializeField] private Player playerPrefab;
    readonly private SyncVar<int> kills = new(0);
    readonly private SyncVar<int> deaths = new(0);
    public event System.Action<int> KillsChanged;
    public event System.Action<int> DeathsChanged;
    private void OnKillsChanged(int numKills)
    {
        KillsChanged?.Invoke(numKills);
    }
    private void OnDeathsChanged(int numDeaths)
    {
        DeathsChanged?.Invoke(numDeaths);
    }
    public int Kills => kills.value;
    public void AddKill()
    {
        kills.value++;
    }
    public int Deaths => deaths.value;
    public void AddDeath()
    {
        deaths.value++;
    }

    readonly private SyncVar<int> respawnCountdown = new(-1);
    public int RespawnCountdown => respawnCountdown.value;
    public event System.Action<int> RespawnCountdownChanged;

    private void OnRespawnCountdownChanged(int value)
    {
        RespawnCountdownChanged?.Invoke(value);
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();
        kills.onChanged += OnKillsChanged;
        deaths.onChanged += OnDeathsChanged;
        respawnCountdown.onChanged += OnRespawnCountdownChanged;

        if (MatchManager.Main.IsStarted) SpawnPlayer();
    }
    protected override void OnDespawned()
    {
        base.OnDespawned();
        kills.onChanged -= OnKillsChanged;
        deaths.onChanged -= OnDeathsChanged;
        respawnCountdown.onChanged -= OnRespawnCountdownChanged;
    }

    public event System.Action<Player> PlayerSpawned;

    public Player CurrentPlayer { get; private set; }

    // run only on server
    // spawn a player for the PlayerSession and give ownership
    // uses the MatchManager singleton to get a spawn point
    public void SpawnPlayer()
    {
        if (!isServer || !owner.HasValue) return;
        if (CurrentPlayer) Destroy(CurrentPlayer.gameObject);

        var point = MatchManager.Main.GetSpawnPoint();
        CurrentPlayer = Instantiate(playerPrefab, point.position, point.rotation);
        CurrentPlayer.GiveOwnership(owner.Value);
        CurrentPlayer.PlayerDied += HandlePlayerDied;
        OnSpawnPlayerRpc(owner.Value, CurrentPlayer);
    }

    public void DespawnPlayer()
    {
        if (!isServer) return;
        if (CurrentPlayer) Destroy(CurrentPlayer.gameObject);
    }

    [TargetRpc]
    private void OnSpawnPlayerRpc(PlayerID playerID, Player player)
    {
        PlayerSpawned?.Invoke(player);
        LocalEventBus.RaisePlayerSpawned();
    }

    private void HandlePlayerDied(Player player, Player attacker)
    {
        if (!isServer) return;
        player.PlayerDied -= HandlePlayerDied;
        OnPlayerDiedRpc(player.owner.Value, attacker);
        Destroy(player.gameObject);
        StopAllCoroutines();
        StartCoroutine(RespawnCountdownRoutine(5, SpawnPlayer));
    }

    [TargetRpc]
    private void OnPlayerDiedRpc(PlayerID playerID, Player attacker)
    {
        LocalEventBus.RaisePlayerDied();
        CameraController.Main.Follow(attacker.transform, CameraController.Mode.Track);
    }

    private System.Collections.IEnumerator RespawnCountdownRoutine(int seconds, System.Action callback)
    {
        for (int i = seconds; i > 0; i--)
        {
            respawnCountdown.value = i;
            yield return new WaitForSeconds(1f);
        }
        respawnCountdown.value = 0;
        callback();
    }
}