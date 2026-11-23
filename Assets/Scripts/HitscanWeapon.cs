using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Hitscan")]
public class HitscanWeaponData : WeaponData
{
    public float range = 80f;
    public LayerMask hitMask = ~0;

    public override bool Fire(AttackContext ctx, out Vector3 hitPoint)
    {
        hitPoint = ctx.origin + ctx.direction * range;

        // todo: use Raycast or Linecast since theyre more efficient
        //       i don't think we actually need to check if were hitting ourselves, based on how the weapons are located in relation to the player character
        var hits = Physics.RaycastAll(ctx.origin, ctx.direction, range, hitMask, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (var hit in hits)
        {
            var target = hit.collider.GetComponentInParent<Player>();
            if (target == null) continue;
            if (!target.owner.HasValue) continue;
            if (target.owner.Value == ctx.attacker.owner.Value) continue;

            hitPoint = hit.point;
            target.TakeDamage(damage, ctx.attacker);
            break;
        }

        Debug.Log($"Firing Hitscan Weapon from {ctx.origin} to {ctx.direction} hitting {hitPoint}");

        return true;
    }
}