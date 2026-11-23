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
    }

    public void EndMatch()
    {
        IsStarted = false;
    }
}