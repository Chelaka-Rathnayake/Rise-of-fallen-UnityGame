using UnityEngine;
using UnityEngine.UI; // Needed for UI Slider
using System.Collections;

public class GunShooting : MonoBehaviour
{
    public float damage = 20f;
    public float range = 100f;
    public float fireRate = 10f;
    public Camera fpsCam;

    public GameObject muzzleFlash;
    public Transform muzzleFlashPoint;
    public GameObject impactEffect;

    private float nextTimeToFire = 0f;

    // ammo
    public int maxAmmo = 25;
    private int currentAmmo;
    public float reloadTime = 2f;
    private bool isReloading = false;

    // ammo bar slider
    public Slider ammoSlider;

    // animetion tigger
    public Animator gunAnimator;

    // sounds
    public AudioClip gunShotSound; // Sound to play when firing
    private AudioSource audioSource; // AudioSource to play sound

    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoBar();  // ammo bar update wenw

        // audio source thiynwd blnn
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (isReloading)
            return;

        // Manual reload
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)
        {
            StartCoroutine(Reload());
            return;
        }

        // Auto reload
        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        currentAmmo--; // 🔽 Reduce ammo
        UpdateAmmoBar(); // Update ammo bar

        // Play gunshot sound with pitch variation for more realism
        if (audioSource != null && gunShotSound != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f); // Adds pitch variation
            audioSource.PlayOneShot(gunShotSound);
        }

        // Muzzle flash
        if (muzzleFlash != null && muzzleFlashPoint != null)
        {
            GameObject flash = Instantiate(muzzleFlash, muzzleFlashPoint.position, muzzleFlashPoint.rotation);
            flash.transform.SetParent(muzzleFlashPoint);
            Destroy(flash, 0.5f);
        }

        // Raycast
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Debug.Log("Hit " + hit.transform.name);

            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            if (impactEffect != null)
            {
                GameObject impactGO = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impactGO, 1f);
            }
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        Debug.Log("Reloading...");

        // Trigger reload animation
        if (gunAnimator != null)
        {
            gunAnimator.SetTrigger("Reload");
        }

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        UpdateAmmoBar(); // Update ammo bar
        isReloading = false;
    }

    // Update ammo bar UI
    void UpdateAmmoBar()
    {
        if (ammoSlider != null)
        {
            ammoSlider.maxValue = maxAmmo;
            ammoSlider.value = currentAmmo;
        }
    }
}
