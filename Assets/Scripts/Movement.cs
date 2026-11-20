using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Movement : MonoBehaviour
{
    public float walkSpeed = 10f;
    public float jumpForce = 6f;
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer = ~0;
    public Animator animator;

    public Transform gun;
    public float gunSwaySpeed = 10f;
    public float gunSwayAmount = 0.02f;

    public float mouseSensitivity = 0.1f;
    public float eyeHeight = 1.6f;

    Rigidbody body;
    Collider col;
    Transform cam;
    Health health;
    Weapon[] guns;
    Weapon currentGun;
    Vector3 startPosition;
    Vector3 gunStartPosition;
    bool isWalking;
    bool jumpRequested;
    float swayTimer;
    float pitch;

    void Awake()
    {
        startPosition = transform.position;
        body = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        animator = GetComponentInChildren<Animator>();
        animator.applyRootMotion = false;
        body.constraints &= ~RigidbodyConstraints.FreezePositionY;

        if (gun == null)
            gun = Camera.main.transform.Find("GunHolder");
        if (gun != null)
            gunStartPosition = gun.localPosition;

        if (GetComponent<Footsteps>() == null)
            gameObject.AddComponent<Footsteps>();
        if (FindFirstObjectByType<ScoreKeeper>() == null)
            gameObject.AddComponent<ScoreKeeper>();
        if (GetComponent<Health>() == null)
            gameObject.AddComponent<Health>();

        health = GetComponent<Health>();
        health.onDied += Die;
    }

    void Start()
    {
        SetUpCamera();
        HideOwnBody();
        FindGuns();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Die()
    {
        ScoreKeeper.npcScore++;
        Respawn();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            jumpRequested = true;

        Look();
        UpdateGunSway();

        if (currentGun == null)
            return;

        if (currentGun.IsEmpty)
            currentGun.Reload();

        SwitchGun();
        HandleReload();
        Shoot();
    }

    void FixedUpdate()
    {
        Vector2 input = ReadMoveInput();
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move.y = 0f;
        move = Vector3.ClampMagnitude(move, 1f);
        isWalking = move.sqrMagnitude > 0.001f;
        animator.speed = isWalking ? 1f : 0f;

        Vector3 velocity = body.linearVelocity;
        velocity.x = move.x * walkSpeed;
        velocity.z = move.z * walkSpeed;

        bool grounded = IsGrounded();
        if (jumpRequested && grounded)
            velocity.y = jumpForce;
        else if (grounded && velocity.y <= 0f)
            velocity.y = 0f;

        jumpRequested = false;
        body.linearVelocity = velocity;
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
            Debug.LogWarning("No guns under Main Camera.");
            return;
        }
        SelectGun(0);
    }

    void Look()
    {
        if (Mouse.current == null)
            return;

        Vector2 look = Mouse.current.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void UpdateGunSway()
    {
        if (gun == null)
            return;

        Vector3 target = gunStartPosition;
        if (isWalking)
        {
            swayTimer += Time.deltaTime * gunSwaySpeed;
            target.x += Mathf.Sin(swayTimer) * gunSwayAmount;
            target.y += Mathf.Abs(Mathf.Cos(swayTimer)) * gunSwayAmount;
        }
        else
        {
            swayTimer = 0f;
        }

        gun.localPosition = Vector3.Lerp(gun.localPosition, target, Time.deltaTime * 10f);
    }

    void SwitchGun()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SelectGun(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame && guns.Length > 1)
            SelectGun(1);
    }

    void SelectGun(int index)
    {
        currentGun = guns[index];
        foreach (Weapon next in guns)
            next.gameObject.SetActive(next == currentGun);
    }

    void HandleReload()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            currentGun.Reload();
    }

    void Shoot()
    {
        if (Mouse.current == null)
            return;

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

    bool IsGrounded()
    {
        Vector3 origin = col.bounds.center;
        float distance = col.bounds.extents.y + groundCheckDistance;
        return Physics.Raycast(origin, Vector3.down, distance, groundLayer, QueryTriggerInteraction.Ignore);
    }

    public void Respawn()
    {
        body.position = startPosition;
        transform.position = startPosition;
        body.linearVelocity = Vector3.zero;
    }

    Vector2 ReadMoveInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return Vector2.zero;

        Vector2 move = Vector2.zero;
        if (keyboard.wKey.isPressed) move.y += 1f;
        if (keyboard.sKey.isPressed) move.y -= 1f;
        if (keyboard.aKey.isPressed) move.x -= 1f;
        if (keyboard.dKey.isPressed) move.x += 1f;
        return Vector2.ClampMagnitude(move, 1f);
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
