using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform player;
    [SerializeField] private EnemyBase enemy;

    [Header("Patrol")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float waitTime = 1f;

    private Transform currentTarget;
    private float waitTimer;

    private Vector3 arenaCenter;
    private bool inCombat;

    void Start()
    {
        currentTarget = pointA;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        agent.isStopped = false;
        agent.ResetPath();
    }

    void Update()
    {
        if (inCombat)
        {
            CombatMove();
            FacePlayer();
            return;
        }

        Patrol();
    }

    void Patrol()
    {
        if (pointA == null || pointB == null)
            return;

        if (agent.remainingDistance <= 0.5f && !agent.pathPending)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                currentTarget = (currentTarget == pointA) ? pointB : pointA;
                agent.SetDestination(currentTarget.position);
                waitTimer = 0f;
            }
        }
        else if (!agent.hasPath)
        {
            agent.SetDestination(currentTarget.position);
        }
    }

    void CombatMove()
    {
        Vector3 toPlayer = transform.position - player.position;
        toPlayer.y = 0;

        float dist = toPlayer.magnitude;

        Vector3 dir;

        if (dist < 3f)
        {
           
            dir = toPlayer.normalized;
        }
        else if (dist > 7f)
        {
           
            dir = -toPlayer.normalized;
        }
        else
        {
            
            dir = Vector3.Cross(Vector3.up, toPlayer.normalized);

            if (Random.value > 0.5f)
                dir = -dir;
        }

        Vector3 target = transform.position + dir * 3f;

        
        Vector3 offset = target - arenaCenter;

        if (offset.magnitude > enemy.ArenaRadius)
        {
            offset = offset.normalized * enemy.ArenaRadius;
            target = arenaCenter + offset;
        }

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void FacePlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0;

        if (dir.sqrMagnitude < 0.01f) return;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(dir),
            8f * Time.deltaTime
        );
    }

    public void EnterCombat(Vector3 center)
    {
        arenaCenter = center;
        inCombat = true;

        agent.isStopped = false;
        agent.ResetPath();

        Debug.Log("Enemy entered combat");
    }

    public void ExitCombat()
    {
        Debug.Log($"EXIT COMBAT CALLED: {name}");
        inCombat = false;

        Debug.Log("Enemy exited combat");

        agent.isStopped = false;
        agent.ResetPath();

        waitTimer = 0f;

        if (pointA != null && pointB != null)
        {
            currentTarget = pointA;
            agent.SetDestination(currentTarget.position);
        }
    }
}