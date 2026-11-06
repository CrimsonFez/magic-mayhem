using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class Wand : MonoBehaviour
{
    public float reloadTime = 1f;
    public float fireRate = 0.15f;
    public int castSize= 20;

    

    public GameObject bullet;
    public Transform bulletSpawnPoint;

    private int currentAmmo;
    private bool isReloading = false;
    private float nextFireTime = 0f;

    private Quaternion initialRotation;
    private Vector3 initialPosition;
    private Vector3 reloadRotationOffset = new Vector3(66, 50, 50);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentAmmo = castSize;
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }
    public void Shoot()
    {
        if (isReloading) return;
        if (Time.time < nextFireTime) return;

        if(currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }
        nextFireTime = Time.time + fireRate;
        currentAmmo--;
        Instantiate(bullet, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
    }

    IEnumerator Reload()
    {
        isReloading = true;

        Quaternion targetlocation = Quaternion.Euler(initialRotation.eulerAngles + reloadRotationOffset);
        float halfReload = reloadTime / 2f;
        float t = 0f;

        while (t < halfReload)
        {
            t += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(initialRotation, targetlocation, t/ halfReload);
            yield return null;
        }

        t = 0f;

        while (t < halfReload)
        {
            t += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(targetlocation, initialRotation, t / halfReload);
            yield return null;
        }
        currentAmmo = castSize;
        isReloading = false;
    }

    public void TryReload()
    {
        if (isReloading) return;
        if (currentAmmo == castSize) return;

        StartCoroutine(Reload());
    }
}
