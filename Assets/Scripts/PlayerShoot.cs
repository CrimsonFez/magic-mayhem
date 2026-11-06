using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public Wand wand;
    private bool isHoldingShoot = false;

    void OnAttack()
    {
        isHoldingShoot = true;
    }

    void OnAttackRelease()
    {
        isHoldingShoot = false;
    }

    void OnReload()
    {
        if (wand != null)    
        wand.TryReload();
    }
    // Update is called once per frame
    void Update()
    {
        if (isHoldingShoot && wand != null)
        {
            wand.Shoot();
        }
    }
}
