using PurrNet;
using UnityEngine;
public class WeaponPickup : NetworkBehaviour
{
    [SerializeField] private WeaponData weapon;
    [SerializeField] private GameObject visual;
    [SerializeField] private Collider trigger;
    [SerializeField] private float respawnTime = 10f; // 0 = one-time

    private SyncVar<bool> available = new(true);

    private void Awake()
    {
        available.onChanged += Apply;
    }

    protected override void OnSpawned(bool asServer)
    {
        Apply(available.value);    // late joiners get the right state
    }

    private void Apply(bool isAvailable)
    {
        if (visual != null) visual.SetActive(isAvailable);
        if (trigger != null) trigger.enabled = isAvailable;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isServer || !available.value) return;

        var player = other.GetComponentInParent<Player>();
        if (player == null || player.IsDead) return;

        var controller = player.GetComponentInChildren<WeaponController>();
        if (controller == null)
        {
            Debug.Log($"player {player} is missing a weapon controller, cannot handle weapon equip");
            return;
        }
        if (!controller.Equip(weapon))
        {
            Debug.Log($"failed to equip weapon for player {player} because their controller doesn't have the specified weapon");
            return;
        }

        available.value = false;

        if (respawnTime > 0f)
            Invoke(nameof(Respawn), respawnTime);
        else
            Destroy(gameObject);       // one-time pickup, despawned for everyone
    }

    private void Respawn()
    {
        available.value = true;
    }
}