using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerShooter : MonoBehaviour
{
    public float mouseSensitivity = 0.1f;
    public float eyeHeight = 1.6f;

    private Transform cam;
    private float pitch;
    private Weapon[] guns;
    private Weapon currentGun;
    private Health health;

    void Start()
    {
        health = GetComponent<Health>();
        SetUpCamera();
        HideOwnBody();
        FindGuns();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Look();
        if (currentGun == null)
            return;

        SwitchGun();
        Reload();
        Shoot();
    }

    void SetUpCamera()
    {
        cam = Camera.main.transform;
        cam.SetParent(transform);
        cam.position = transform.position + Vector3.up * eyeHeight;
        cam.rotation = transform.rotation;
    }

    void HideOwnBody()
    {
        foreach (Renderer part in GetComponentsInChildren<Renderer>())
        {
            if (part.transform.IsChildOf(cam))
                part.shadowCastingMode = ShadowCastingMode.Off;
            else
                part.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        }
    }

    void FindGuns()
    {
        guns = cam.GetComponentsInChildren<Weapon>(true);
        if (guns.Length == 0)
        {
            Debug.LogWarning("No guns under Main Camera. In Unity use Tools > Set Up Guns On Camera.");
            return;
        }
        SelectGun(0);
    }

    void Look()
    {
        Vector2 look = Mouse.current.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void SwitchGun()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SelectGun(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame && guns.Length > 1)
            SelectGun(1);
    }

    void SelectGun(int index)
    {
        currentGun = guns[index];
        foreach (Weapon gun in guns)
            gun.gameObject.SetActive(gun == currentGun);
    }

    void Reload()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            currentGun.Reload();
    }

    void Shoot()
    {
        bool pressed = currentGun.holdToFire
            ? Mouse.current.leftButton.isPressed
            : Mouse.current.leftButton.wasPressedThisFrame;

        if (!pressed || !currentGun.Shoot())
            return;

        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit))
        {
            FindPlayerScript robot = hit.collider.GetComponentInParent<FindPlayerScript>();
            if (robot != null)
                robot.GetComponent<Health>().TakeDamage(currentGun.damage);
        }
    }

    void OnGUI()
    {
        DrawHealth();

        if (currentGun == null)
            return;

        string text = currentGun.IsReloading
            ? "RELOADING " + currentGun.CooldownLeft.ToString("0.0") + "s"
            : "Shots " + currentGun.ShotsLeft + " / " + currentGun.shotsBeforeOverheat;

        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerRight };
        style.normal.textColor = currentGun.IsReloading ? Color.yellow : Color.white;
        GUI.Label(new Rect(Screen.width - 420, Screen.height - 60, 400, 40), text, style);
    }

    void DrawHealth()
    {
        if (health == null)
            return;

        float fraction = Mathf.Clamp01(health.current / health.maxHealth);
        Rect bar = new Rect(20, Screen.height - 60, 300, 32);

        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(bar, Texture2D.whiteTexture);

        GUI.color = Color.Lerp(Color.red, Color.green, fraction);
        GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * fraction, bar.height), Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        style.normal.textColor = Color.white;
        GUI.Label(bar, "HP " + Mathf.CeilToInt(health.current), style);
    }
}
