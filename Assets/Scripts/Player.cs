using PurrNet;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private SyncVar<int> health = new(100);
    [SerializeField] private SyncVar<int> kills = new(0);
    [SerializeField] float respawnDelay = 3f;

    public int Health
    {
        get
        {
            return health.value;
        }
    }
    public int Kills
    {
        get
        {
            return kills.value;
        }
    }

    public bool IsDead
    {
        get
        {
            return Health == 0;
        }
    }

    private void Awake()
    {
        health.onChanged += OnHealthChanged;
        kills.onChanged += OnKillsChanged;
    }

    private void OnHealthChanged(int newValue)
    {
        Debug.Log($"Health: {newValue}");

        // todo: update UI
    }

    private void OnKillsChanged(int newValue)
    {
        Debug.Log("player got a kill");

        // todo: update UI
    }

    // Server-only: call this from hit detection
    public void TakeDamage(int amount, Player attacker)
    {
        if (!isServer) return;

        health.value = Mathf.Max(0, health.value - amount);

        if (health.value == 0)
        {
            if (attacker != null) attacker.kills.value += 1;
            // todo: respawn / despawn logic here
        }
    }
}