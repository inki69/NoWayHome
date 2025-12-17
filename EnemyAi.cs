using UnityEngine;
using UnityEngine.AI;

public class EnemyAi : MonoBehaviour
{
    NavMeshAgent agent;
    Animator anim;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    int patrolIndex = 0;
    public float patrolSpeed = 3.5f;

    [Header("Detection")]
    public Transform player;
    public float detectDistance = 8f;

    [Header("Chase")]
    public float chaseSpeed = 5f;

    enum EnemyState { Patrol, Chase }
    EnemyState state = EnemyState.Patrol;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        player = GameObject.FindGameObjectWithTag("Player").transform;

        agent.updateRotation = true;
        agent.speed = patrolSpeed;

        if (patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }

    void Update()
    {
        anim.SetFloat("Speed", agent.velocity.magnitude);

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (state)
        {
            case EnemyState.Patrol:
                Patrol();

                if (distanceToPlayer <= detectDistance)
                {
                    state = EnemyState.Chase;
                }
                break;

            case EnemyState.Chase:
                Chase();
                break;
        }
    }

    void Patrol()
    {
        agent.speed = patrolSpeed;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }

    void Chase()
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

}
