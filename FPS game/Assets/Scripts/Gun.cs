using UnityEngine;
using System.Collections;
public class Gun : MonoBehaviour
{

    public float reloadTime = 1f;
    public float fireRate = 0.15f;
    public int magSize = 20;
    public GameObject bullet;
    public Transform bulletSpawnPoint;

    private int currentAmmo;
    private bool isReloading = false;
    private float nextTimeToFire = 0f;

    private Quaternion initialRotation;
    private Vector3 initialPosition;
    private Vector3 reloadRotationOffset = new Vector3(66, 50, 50);
    void Start()
    {
        currentAmmo = magSize;
        initialRotation = transform.localRotation;
        initialPosition = transform.localPosition;
    }

    public void Shoot()
    {
        if (isReloading) return;
        if (Time.time < nextTimeToFire) return;

        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;


        }
        nextTimeToFire = Time.time + fireRate;
        currentAmmo--;

Vector3 shootDirection = bulletSpawnPoint.forward;

Instantiate(
    bullet,
    bulletSpawnPoint.position,
    Quaternion.LookRotation(shootDirection, bulletSpawnPoint.up)
);




    }


    IEnumerator Reload()
{
    isReloading = true;

    Quaternion targetRotation = Quaternion.Euler(
        initialRotation.eulerAngles + reloadRotationOffset
    );

    float halfReload = reloadTime / 2f;
    float t = 0f;

    // Rotate gun into reload position
    while (t < halfReload)
    {
        t += Time.deltaTime;

        transform.localRotation = Quaternion.Slerp(
            initialRotation,
            targetRotation,
            t / halfReload
        );

        yield return null;
    }

    t = 0f;

    // Rotate gun back to original position
    while (t < halfReload)
    {
        t += Time.deltaTime;

        transform.localRotation = Quaternion.Slerp(
            targetRotation,
            initialRotation,
            t / halfReload
        );

        yield return null;
    }

    transform.localRotation = initialRotation;

    currentAmmo = magSize;
    isReloading = false;
}


    public void TryReload()
    {
        if (isReloading) return;
        if (currentAmmo == magSize) return;

        StartCoroutine(Reload());
    }
}
