using Unity.VisualScripting;
using UnityEngine;

public class UIEventBus
{
    public static System.Action<int> HealthChanged;
    public static void RaiseHealthChanged(int value)
    {
        HealthChanged?.Invoke(value);
    }
}