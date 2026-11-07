using UnityEngine;

public enum WeaponHolderType
{
    Wand,
    Staff
}

public struct ShotContext
{
    public Player shooter;
    public Vector3 origin;
    public Vector3 direction;
    public Vector3 aimPoint;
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

    // Server only. Returns true if the shot ended instantly and a tracer should be drawn to 'end'.
    public abstract bool Fire(ShotContext shot, out Vector3 end);
}
