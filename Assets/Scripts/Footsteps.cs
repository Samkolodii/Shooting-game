using UnityEngine;

public class Footsteps : MonoBehaviour
{
    public AudioClip[] stepSounds;
    public float stepDistance = 2f;
    public float volume = 0.5f;
    public bool spatial = false;
    public float hearingDistance = 25f;

    private AudioSource audioSource;
    private Vector3 lastPosition;
    private float walked;

    void Start()
    {
        GameObject speaker = new GameObject("Footsteps Audio");
        speaker.transform.SetParent(transform, false);
        audioSource = speaker.AddComponent<AudioSource>();

        if (spatial)
        {
            audioSource.spatialBlend = 1f;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.minDistance = 3f;
            audioSource.maxDistance = hearingDistance;
            audioSource.dopplerLevel = 0f;
        }

        if (stepSounds == null || stepSounds.Length == 0)
            stepSounds = Resources.LoadAll<AudioClip>("Footsteps");

        lastPosition = transform.position;
    }

    void Update()
    {
        Vector3 moved = transform.position - lastPosition;
        moved.y = 0f;
        lastPosition = transform.position;

        if (moved.magnitude > 2f)
            return;

        walked += moved.magnitude;
        if (walked < stepDistance)
            return;

        walked = 0f;
        if (stepSounds.Length > 0)
            audioSource.PlayOneShot(stepSounds[Random.Range(0, stepSounds.Length)], volume);
    }
}
