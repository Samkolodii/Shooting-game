using UnityEngine;
using UnityEngine.AI;

public class FindPlayerScript : MonoBehaviour
{
    public float stepLoudness = 3f;
    public float stepHearingDistance = 40f;
    public float respawnDistance = 200f;

    NavMeshAgent agent;
    Transform player;
    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        GetComponent<Animator>().Play("Run_Aim");

        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = 5f;

        if (GetComponent<RobotShooter>() == null)
            gameObject.AddComponent<RobotShooter>();

        if (GetComponent<Footsteps>() == null)
        {
            Footsteps steps = gameObject.AddComponent<Footsteps>();
            steps.spatial = true;
            steps.volume = stepLoudness;
            steps.hearingDistance = stepHearingDistance;
        }

        if (GetComponent<Health>() == null)
            gameObject.AddComponent<Health>();
        GetComponent<Health>().onDied += Die;

        player = GameObject.Find("Player").GetComponentInChildren<Movement>().transform;
    }

    void Update()
    {
        agent.SetDestination(player.position);
    }

    void Die()
    {
        ScoreKeeper.playerScore++;
        Vector3 spot = SpawnPoint.FarFrom(startPosition, new[] { player.position }, respawnDistance);
        agent.Warp(spot);
    }
}
