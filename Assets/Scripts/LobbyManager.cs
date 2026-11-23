using System.Collections.Generic;
using PurrNet;
using UnityEngine;

// the Lobby Manager is responsible for changing the scene once all the players area ready
// it uses events to broadcast state changes to the UI
public class LobbyManager : NetworkBehaviour
{
    readonly private SyncDictionary<PlayerID, bool> readyMap = new();

    public event System.Action ReadyChanged;    

    private void OnReadyMapChanged(SyncDictionaryChange<PlayerID, bool> change)
    {
        Debug.Log($"ready map changed: {change}");
        ReadyChanged?.Invoke();

        if (!isServer) return;
        // only run countdown on server
        if (ReadyCount == PlayerCount)
        {
            StartCountdown();
        } else if (Countdown != -1)
        {
            CancelCountdown();
        }
    }

    // countdown is -1 when not running
    readonly private SyncVar<int> countdown = new(-1);
    public int Countdown => countdown.value;
    public event System.Action<int> CountdownChanged;

    private void OnCountdownChanged(int value)
    {
        CountdownChanged?.Invoke(value);
    }

    private void StartCountdown(int seconds = 5)
    {
        if (!isServer) return;
        Debug.Log("starting countdown");
        StopAllCoroutines();
        StartCoroutine(CountdownRoutine(seconds));
    }

    private static readonly WaitForSeconds OneSecond = new(1f);
    private System.Collections.IEnumerator CountdownRoutine(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            countdown.value = i;
            yield return OneSecond;
        }
        countdown.value = 0;
        
        networkManager.sceneModule.LoadSceneAsync("Librarium");
    }

    private void CancelCountdown()
    {
        if (!isServer) return;
        Debug.Log("stopping countdown");
        StopAllCoroutines();
        countdown.value = -1;
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();
        readyMap.onChanged += OnReadyMapChanged;
        countdown.onChanged += OnCountdownChanged;
        // because LobbyManager is a NetworkBehaviour it already has networkManager as a property
        networkManager.onPlayerJoined += HandlePlayerJoin;
        networkManager.onPlayerLeft += HandlePlayerLeft;

        ReadyChanged?.Invoke();
        CountdownChanged?.Invoke(countdown.value);
    }

    protected override void OnDespawned()
    {
        base.OnDespawned();
        readyMap.onChanged -= OnReadyMapChanged;
        countdown.onChanged -= OnCountdownChanged;
        networkManager.onPlayerJoined -= HandlePlayerJoin;
        networkManager.onPlayerLeft -= HandlePlayerLeft;
    }

    public bool Ready
    {
        get
        {
            if (localPlayer.HasValue)
            {
                if (readyMap.TryGetValue(localPlayer.Value, out var value))
                {
                    return value;
                }
            }
            return false;
        }

        set
        {
            if (localPlayer.HasValue)
            {
                SetReadyState(value);
            }
        }
    }

    private void HandlePlayerJoin(PlayerID player, bool isReconnect, bool asServer)
    {
        ReadyChanged?.Invoke();
        if (!asServer) return;
        this.readyMap[player] = false;
    }

    private void HandlePlayerLeft(PlayerID player, bool asServer)
    {
        ReadyChanged?.Invoke();
        if (!asServer) return;
        readyMap.Remove(player);
    }
    
    // because the player tracker will be 
    [ServerRpc(requireOwnership: false)]
    private void SetReadyState(bool value, RPCInfo info = default)
    {
        // use rpcinfo to get the players id
        readyMap[info.sender] = value;
    }

    public int ReadyCount
    {
        get
        {
            {
                var count = 0;
                foreach (var player in readyMap)
                {
                    if (player.Value == true)
                    {
                        count++;
                    }
                }
                return count;
            }
        }
    }

    public int PlayerCount => networkManager != null ? networkManager.playerCount : -1;
}