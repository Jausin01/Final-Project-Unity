using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public EnemyBase enemy;
    public float idealDistance = 6f;

    private NavMeshAgent agent;
    private Vector3 arenaCenter;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (!CombatManager.Instance.IsInCombat)
            return;

        Move();
        FacePlayer();
    }

    void Move()
    {
        Vector3 toPlayer = transform.position - player.position;
        toPlayer.y = 0;

        float dist = toPlayer.magnitude;

        Vector3 moveDir;

        if (dist < idealDistance * 0.8f)
        {
            moveDir = toPlayer.normalized; // recua
        }
        else if (dist > idealDistance * 1.2f)
        {
            moveDir = -toPlayer.normalized; // aproxima
        }
        else
        {
            moveDir = Vector3.Cross(Vector3.up, toPlayer.normalized);
            if (Random.value > 0.5f)
                moveDir = -moveDir;
        }

        Vector3 target = transform.position + moveDir * 3f;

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
}