using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Hitscan")]
public class HitscanWeaponData : WeaponData
{
    public float range = 80f;
    public LayerMask hitMask = ~0;

    public override bool Fire(ShotContext shot, out Vector3 hitPoint)
    {
        hitPoint = shot.origin + shot.direction * range;

        // todo: use Raycast or Linecast since theyre more efficient
        //       i don't think we actually need to check if were hitting ourselves, based on how the weapons are located in relation to the player character
        var hits = Physics.RaycastAll(shot.origin, shot.direction, range, hitMask, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (var hit in hits)
        {
            var target = hit.collider.GetComponentInParent<Player>();
            if (target == shot.shooter) continue;

            hitPoint = hit.point;
            if (target != null) target.TakeDamage(damage, shot.shooter);
            break;
        }

        Debug.Log($"Firing Hitscan Weapon from {shot.origin} to {shot.direction} hitting {hitPoint}");

        return true;
    }
}