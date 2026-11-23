using PurrNet;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private SyncVar<int> health = new(100);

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

    private void Awake()
    {
        health.onChanged += OnHealthChanged;
    }

    public event System.Action PlayerChanged;
    public event System.Action<Player> PlayerDied;

    private void OnHealthChanged(int newValue)
    {
        Debug.Log($"Health: {newValue}");

        PlayerChanged?.Invoke();
    }

    // Server-only: call this from hit detection
    public void TakeDamage(int amount, PlayerID attacker)
    {
        if (!isServer) return;

        health.value = Mathf.Max(0, health.value - amount);

        if (health.value == 0)
        {
            Debug.Log($"killing player {owner.Value}");
            if (PlayerSession.TryGetPlayer(attacker, out var attackerSession))
            {
                attackerSession.AddKill();
            }
            if (PlayerSession.TryGetLocal(out var localSession))
            {
                localSession.AddDeath();
            }
            PlayerDied?.Invoke(this);
        }
    }
}