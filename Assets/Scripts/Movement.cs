using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public float walkSpeed = 10f;
    public float respawnDistance = 200f;
    public float maxSlopeAngle = 40f;
    public Animator animator;

    public Transform gun;
    public float gunSwaySpeed = 10f;
    public float gunSwayAmount = 0.02f;

    Rigidbody body;
    Vector3 startPosition;
    bool isWalking;
    Vector3 gunStartPosition;
    float swayTimer;

    void Awake()
    {
        startPosition = transform.position;
        body = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        animator.applyRootMotion = false;

        if (gun == null)
            gun = Camera.main.transform.Find("GunHolder");
        if (gun != null)
            gunStartPosition = gun.localPosition;

        if (GetComponent<PlayerShooter>() == null)
            gameObject.AddComponent<PlayerShooter>();
        if (GetComponent<Footsteps>() == null)
            gameObject.AddComponent<Footsteps>();
        if (FindFirstObjectByType<ScoreKeeper>() == null)
            gameObject.AddComponent<ScoreKeeper>();
        if (GetComponent<Health>() == null)
            gameObject.AddComponent<Health>();
        GetComponent<Health>().onDied += Die;
    }

    void Die()
    {
        ScoreKeeper.npcScore++;
        Respawn();
    }

    void FixedUpdate()
    {
        Vector2 input = ReadMoveInput();
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move.y = 0f;
        move = Vector3.ClampMagnitude(move, 1f);
        isWalking = move.sqrMagnitude > 0.001f;
        animator.speed = isWalking ? 1f : 0f;

        // Follow ground slope up to maxSlopeAngle
        if (Physics.Raycast(transform.position + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 1.5f)
            && Vector3.Angle(hit.normal, Vector3.up) <= maxSlopeAngle)
        {
            if (isWalking)
                move = Vector3.ProjectOnPlane(move, hit.normal).normalized;
            body.linearVelocity = move * walkSpeed;
            return;
        }

        move *= walkSpeed;
        move.y = body.linearVelocity.y;
        body.linearVelocity = move;
    }

    void Update()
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

    public void Respawn()
    {
        FindPlayerScript[] robots = FindObjectsByType<FindPlayerScript>(FindObjectsSortMode.None);
        Vector3[] robotPositions = new Vector3[robots.Length];
        for (int i = 0; i < robots.Length; i++)
            robotPositions[i] = robots[i].transform.position;

        Vector3 spot = SpawnPoint.FarFrom(startPosition, robotPositions, respawnDistance);
        body.position = spot;
        transform.position = spot;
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
}
