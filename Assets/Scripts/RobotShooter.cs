using UnityEngine;

public class RobotShooter : MonoBehaviour
{
    public float secondsBetweenShots = 2f;
    public float hitChance = 0.3f;
    public float damage = 20f;
    public float shootRange = 50f;

    public Color flashColor = Color.red;
    public float flashTime = 0.1f;
    public float flashRange = 6f;
    public float flashBrightness = 5f;

    private Transform player;
    private AudioSource audioSource;
    private AudioClip shotSound;
    private float nextShotTime;
    private Light muzzleFlash;
    private Transform hand;

    void Start()
    {
        player = GameObject.Find("Player").GetComponentInChildren<Movement>().transform;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
        shotSound = Resources.Load<AudioClip>("ShootingSound/laser_02");

        hand = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightHand);
        if (hand == null)
            hand = transform;

        muzzleFlash = new GameObject("Muzzle Flash").AddComponent<Light>();
        muzzleFlash.transform.SetParent(hand, false);
        muzzleFlash.type = LightType.Point;
        muzzleFlash.color = flashColor;
        muzzleFlash.range = flashRange;
        muzzleFlash.intensity = flashBrightness;
        muzzleFlash.shadows = LightShadows.None;
        muzzleFlash.enabled = false;
    }

    void Update()
    {
        if (Time.time < nextShotTime || !CanSeePlayer())
            return;

        nextShotTime = Time.time + secondsBetweenShots;
        FacePlayer();
        Shoot();
    }

    bool CanSeePlayer()
    {
        Vector3 from = transform.position + Vector3.up;
        Vector3 to = player.position + Vector3.up;

        if (Vector3.Distance(from, to) > shootRange)
            return false;

        if (Physics.Linecast(from, to, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return hit.collider.GetComponentInParent<Movement>() != null;
        return true;
    }

    void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    void Shoot()
    {
        audioSource.PlayOneShot(shotSound);

        muzzleFlash.transform.position = hand.position + transform.forward * 0.5f;
        muzzleFlash.enabled = true;
        Invoke(nameof(HideFlash), flashTime);

        if (Random.value > hitChance)
            return;

        Vector3 from = transform.position + Vector3.up;
        Vector3 direction = (player.position + Vector3.up) - from;

        if (Physics.Raycast(from, direction, out RaycastHit hit, shootRange))
        {
            Movement target = hit.collider.GetComponentInParent<Movement>();
            if (target != null)
                target.GetComponent<Health>().TakeDamage(damage);
        }
    }

    void HideFlash()
    {
        muzzleFlash.enabled = false;
    }
}
