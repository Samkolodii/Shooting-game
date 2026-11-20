using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    public float damage = 25f;
    public float shotsPerSecond = 5f;
    public bool holdToFire = false;
    public AudioClip shotSound;

    public int shotsBeforeOverheat = 20;
    public float cooldownTime = 5f;

    public Light muzzleFlash;
    public float flashTime = 0.05f;
    public float flashRange = 4f;
    public float flashBrightness = 3f;
    public Color flashColor = new Color(0.4f, 0.8f, 1f);

    AudioSource audioSource;
    float nextShotTime;
    int shotsFired;
    bool reloading;
    float reloadEndTime;

    public bool IsReloading => reloading;
    public float CooldownLeft => reloading ? Mathf.Max(0f, reloadEndTime - Time.time) : 0f;
    public int ShotsLeft => shotsBeforeOverheat - shotsFired;
    public bool IsEmpty => shotsFired >= shotsBeforeOverheat;

    public abstract void Reset();

    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        if (muzzleFlash == null)
            muzzleFlash = GetComponentInChildren<Light>(true);
        if (muzzleFlash != null)
        {
            muzzleFlash.range = flashRange;
            muzzleFlash.intensity = flashBrightness;
            muzzleFlash.color = flashColor;
            muzzleFlash.enabled = false;
        }
    }

    void Update()
    {
        if (reloading && Time.time >= reloadEndTime)
        {
            shotsFired = 0;
            reloading = false;
        }
        
        if(shotsFired == shotsBeforeOverheat){Reload();}
    }

    public void Reload()
    {
        if (reloading || shotsFired == 0)
            return;

        reloading = true;
        reloadEndTime = Time.time + cooldownTime;
    }

    public bool Shoot()
    {
        if (reloading || IsEmpty || Time.time < nextShotTime)
            return false;

        nextShotTime = Time.time + 1f / shotsPerSecond;
        shotsFired++;

        if (shotSound != null)
            audioSource.PlayOneShot(shotSound);

        if (muzzleFlash != null)
        {
            muzzleFlash.enabled = true;
            Invoke(nameof(HideFlash), flashTime);
        }
        return true;
    }

    void HideFlash()
    {
        if (muzzleFlash != null)
            muzzleFlash.enabled = false;
    }

    void OnDisable()
    {
        HideFlash();
    }
}
