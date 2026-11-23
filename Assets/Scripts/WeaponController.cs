using PurrNet;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : NetworkBehaviour
{
    [Header("Input")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private UnityEngine.InputSystem.PlayerInput playerInput;

    [Header("Weapons")]
    // the list of weapons that players can use in the game
    [SerializeField] private WeaponData[] availableWeapons;
    // index of a weapon that should be equiped
    [SerializeField] private SyncVar<int> equippedIndex = new(-1);
    // distance from the eye level position that is acceptable for firing from
    [SerializeField] private float maxOriginOffset = 1f;

    [Header("Visuals")]
    // the location where staffs should be
    [SerializeField] private Transform staffHolder;
    // the location where wands should be
    [SerializeField] private Transform wandHolder;
    [SerializeField] private Transform handHolder;

    [Header("References")]
    [SerializeField] private Player player;

    private WeaponModel _currentModel;
    
    // server-side cooldown
    private float _nextFireTime;
    
    // client-side, stops spamming RPCs
    private float _nextLocalFireTime;

    // the currently equiped weapon's data
    private WeaponData Current
    {
        get
        {
            int i = equippedIndex.value;
            if (availableWeapons == null || i < 0 || i >= availableWeapons.Length)
            {
                return null;
            }

            return availableWeapons[i];
        }
    }

    private InputAction _fire;

    // use start to get stuff from other components
    private void Start()
    {
        _fire = playerInput.actions["Fire"];
    }

    // use awake to setup our stuff
    private void Awake()
    {
        equippedIndex.onChanged += _ => RefreshModel();
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();
        RefreshModel();
        shotsRemaining.onChanged += OnShotsRemainingChanged;
    }

    protected override void OnDespawned()
    {
        base.OnDespawned();
        shotsRemaining.onChanged -= OnShotsRemainingChanged;
    }

    private bool _hasFired;
    readonly private SyncVar<int> shotsRemaining = new(0);
    private void Update()
    {
        if (!isOwner) return;
        if (cameraTransform == null || player.IsDead) return;

        bool shouldFire = false;
        var weapon = Current;
        if (weapon == null) return;
        
        if (weapon.automatic)
        {
            if (_fire.IsPressed() && Time.time >= _nextLocalFireTime)
            {
                shouldFire = true;
            }
        }
        else
        {
            // if its a semi-auto weapon then we need to check if its fired already while the button is pressed
            // this is hard to do server side so we just wont
            if (!_fire.IsPressed())
            {
                // reset when not pressed
                _hasFired = false;
            }
            else if (!_hasFired && Time.time >= _nextLocalFireTime)
            {
                _hasFired = true;
                shouldFire = true;
            }
        }

        if (shouldFire)
        {
            _nextLocalFireTime = Time.time + weapon.cooldown;

            // tell the server where the camera is and where its looking
            FireServer(cameraTransform.position, cameraTransform.forward);
        }
    }

    private const float EyeHeight = 1.7f;

    // this code runs on the servers version of the WeaponController for a player
    [ServerRpc]
    private void FireServer(Vector3 origin, Vector3 direction)
    {
        if (player.IsDead || Current == null) return;
        if (Time.time < _nextFireTime) return;

        _nextFireTime = Time.time + Current.cooldown * 0.9f;

        Vector3 eyePos = transform.position + Vector3.up * EyeHeight;

        // use sqrMagnitude to calculate length between the vector3s and compare to maxOriginOffset
        // use sqrMagnitued instead of magnitude since its cheaper to run
        if ((origin - eyePos).sqrMagnitude > maxOriginOffset * maxOriginOffset)
        {
            Debug.Log($"position of firing was too far away from player eyePos");
            return;
        }

        Vector3 aimPoint = origin + direction * 100f;

        // get the point the player is looking at and overwrite aimPoint if it hits
        if (Physics.Raycast(origin, direction, out RaycastHit hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore))
        {
            aimPoint = hit.point;
        }
        
        // get the muzzle position and direction to the aim point relative to the muzzle position
        var muzzlePos = _currentModel.Muzzle.position;
        var directionRelMuzzle = (aimPoint - muzzlePos).normalized;

        var shot = new AttackContext
        {
            attacker = owner.Value,
            origin = muzzlePos,
            direction = directionRelMuzzle,
            aimPoint = aimPoint
        };

        // run the attack logic and if it's an instance attack broadcast the tracer to all clients
        if (Current.Fire(shot, out Vector3 end))
        {
            SpawnTracer(equippedIndex.value, muzzlePos, end);
        }

        if (Current.hasCapacity)
        {
            shotsRemaining.value--;
            if (shotsRemaining.value == 0)
            {
                equippedIndex.value = -1;
                RefreshModel();
            }
        }
    }

    // the server tells each client to run this code
    // each client has its own version of the tracer being spawned
    [ObserversRpc]
    private void SpawnTracer(int weaponIndex, Vector3 from, Vector3 to)
    {
        if (weaponIndex < 0 || weaponIndex >= availableWeapons.Length) return;

        var tracerPrefab = availableWeapons[weaponIndex].tracerPrefab;
        if (tracerPrefab == null) return;

        var tracer = Instantiate(tracerPrefab);
        tracer.Init(_currentModel.Muzzle.position, to);
    }

    // return the transform which should be used to parent the weapon prefab
    private Transform GetHolder(WeaponData weapon)
    {
        if (isOwner)
        {
            if (weapon.holderType == WeaponHolderType.Wand) return this.wandHolder;
            if (weapon.holderType == WeaponHolderType.Staff) return this.staffHolder;
        } else
        {
            return this.handHolder;
        }
        return null;
    }

    // spawn the weapon model and place under the specified holder
    private void RefreshModel()
    {
        if (_currentModel != null) Destroy(_currentModel.gameObject);
        _currentModel = null;

        var weapon = Current;
        if (weapon == null || weapon.modelPrefab == null) return;

        var holder = GetHolder(weapon);
        if (holder == null)
        {
            Debug.Log($"failed to get holder for weapon {weapon}", this);
            return;
        }

        _currentModel = Instantiate(weapon.modelPrefab, holder);
    }

    // equip the specified weapon
    // runs on server only
    // i.e. called from weapon pickup script
    // returns true when weapon equipped
    // returns false when equipping failed
    public bool Equip(WeaponData weapon)
    {
        if (!isServer) return false;

        int index = System.Array.IndexOf(availableWeapons, weapon);
        if (index < 0) return false;

        equippedIndex.value = index;
        shotsRemaining.value = weapon.capacity;
        return true;
    }

    private void OnShotsRemainingChanged(int value)
    {
        if (!isOwner) return;
        LocalEventBus.RaiseAmmoChange(value);
    }
}