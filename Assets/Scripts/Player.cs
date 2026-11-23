using PurrNet;
using UnityEngine;

public class Player : NetworkBehaviour
{
    readonly private SyncVar<int> health = new(100);

    public int Health
    {
        get
        {
            return health.value;
        }
    }

    public bool IsDead
    {
        get
        {
            return Health == 0;
        }
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();
        if (!isOwner) return;
        health.onChanged += OnHealthChanged;
        OnHealthChanged(health.value);
    }

    protected override void OnDespawned()
    {
        base.OnDespawned();
        if (!isOwner) return;
        health.onChanged -= OnHealthChanged;
    }

    public event System.Action PlayerChanged;
    public event System.Action<Player, Player> PlayerDied;

    private void OnHealthChanged(int newValue)
    {
        if (!isOwner) return;
        Debug.Log($"Health: {newValue}");
        LocalEventBus.RaiseHealthChanged(newValue);
    }

    // Server-only: call this from hit detection
    public void TakeDamage(int amount, Player attacker)
    {
        if (!isServer) return;

        health.value = Mathf.Max(0, health.value - amount);

        if (health.value == 0)
        {
            Debug.Log($"killing player {owner.Value}");
            if (PlayerSession.TryGetPlayer(attacker.owner.Value, out var attackerSession))
            {
                attackerSession.AddKill();
            }
            if (PlayerSession.TryGetPlayer(owner.Value, out var localSession))
            {
                localSession.AddDeath();
            }
            PlayerDied?.Invoke(this, attacker);
        }
    }
}