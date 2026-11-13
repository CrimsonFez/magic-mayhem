using PurrNet;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerBodyVisibility : NetworkBehaviour
{
    [SerializeField] Camera playerCamera;

    Renderer[] _bodyRenderers;

    void Awake()
    {
        _bodyRenderers = GetComponentsInChildren<Renderer>(true);
    }

    protected override void OnSpawned()
    {
        ApplyVisibility(isOwner);
    }

    // Covers ownership being transferred or assigned after spawn
    protected override void OnOwnerChanged(PlayerID? oldOwner, PlayerID? newOwner, bool asServer)
    {
        ApplyVisibility(isOwner);
    }

    void ApplyVisibility(bool isLocal)
    {
        var mode = isLocal ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;

        foreach (var r in _bodyRenderers)
            r.shadowCastingMode = mode;

    }
}