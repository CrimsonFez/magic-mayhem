using UnityEngine;

public enum WeaponHolderType
{
    Wand,
    Staff
}

public abstract class WeaponData : ScriptableObject
{
    [Header("Visuals")]
    public WeaponModel modelPrefab;
    public WeaponHolderType holderType;
    public ShotTracer tracerPrefab;

    [Header("Stats")]
    public int damage = 20;
    public float cooldown = 0.4f;
    public bool automatic = true;
    public bool hasCapacity = true;
    public int capacity = 10;

    // Server only. Returns true if the shot ended instantly and a tracer should be drawn to 'end'.
    public abstract bool Fire(AttackContext ctx, out Vector3 end);
}
