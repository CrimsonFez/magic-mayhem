// raise these events to update local UI
public class LocalEventBus
{
    public static System.Action<int> HealthChanged;
    public static void RaiseHealthChanged(int value)
    {
        HealthChanged?.Invoke(value);
    }
    public static System.Action<int> AmmoChanged;
    public static void RaiseAmmoChange(int value)
    {
        AmmoChanged?.Invoke(value);
    }

    public static System.Action PlayerSpawned;
    public static void RaisePlayerSpawned()
    {
        PlayerSpawned?.Invoke();
    }

    public static System.Action PlayerDied;
    public static void RaisePlayerDied()
    {
        PlayerDied?.Invoke();
    }
}