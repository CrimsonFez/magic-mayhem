using System.Collections.Generic;
using PurrNet;
using UnityEngine;

public class MatchManager : NetworkBehaviour
{
    public static MatchManager Main { get; private set; }

    public event System.Action<Player> OnPlayerSpawned;

    protected override void OnSpawned()
    {
        base.OnSpawned();
        Main = this;
        if (isServer) StartMatch();
    }

    protected override void OnDespawned()
    {
        base.OnDespawned();
    }

    [SerializeField] private List<Transform> spawnPoints = new();

    public Transform GetSpawnPoint()
    {
        if (spawnPoints.Count == 0)
        {
            Debug.LogError("No spawn points assigned.");
            return null;
        }

        var players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        Transform spawnPoint = spawnPoints[0];
        var bestDist = float.MinValue;

        foreach (var point in spawnPoints)
        {
            var closestDist = float.MaxValue;
            foreach (var player in players)
            {
                var sqr = (point.position - player.transform.position).sqrMagnitude;
                if (sqr < closestDist) closestDist = sqr;
            }

            if (closestDist > bestDist)
            {
                bestDist = closestDist;
                spawnPoint = point;
            }
        }

        return spawnPoint;
    }

    public bool IsStarted { get; private set; }

    public void StartMatch()
    {
        IsStarted = true;
        foreach (var session in PlayerSession.allPlayers)
        {
            session.Value.SpawnPlayer();
        }
        StartCoroutine(CountdownRoutine(90, EndMatch));
    }

    public void EndMatch()
    {
        IsStarted = false;
        foreach (var session in PlayerSession.allPlayers)
        {
            session.Value.DespawnPlayer();
        }
        MatchEnded?.Invoke();
        StartCoroutine(CountdownRoutine(3, () => networkManager.sceneModule.LoadSceneAsync("Lobby")));
    }

    public SyncEvent MatchEnded = new(false);

    public SyncVar<int> Countdown = new(-1);

    private static readonly WaitForSeconds OneSecond = new(1f);

    private System.Collections.IEnumerator CountdownRoutine(int seconds, System.Action callback)
    {
        for (int i = seconds; i > 0; i--)
        {
            Countdown.value = i;
            yield return OneSecond;
        }
        Countdown.value = 0;
        callback();
    }
}