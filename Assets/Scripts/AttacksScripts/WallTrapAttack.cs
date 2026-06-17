using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Wall Trap")]
public class WallTrapAttack : EnemyAttackPattern
{
    [Header("Wall Settings")]
    public GameObject wallPrefab;
    public float damageOnHit = 10f;
    public float moveSpeed = 5f;
    public float spawnDistance = 2f;
    public float heightOffset = 0f;

    public override IEnumerator Execute(EnemyAttackContext context)
    {
        Debug.Log("Wall Trap preparing...");

        CombatFeedbackSystem.Instance.PlayEnemyAttack(context.enemyBase);
        
        yield return new WaitForSeconds(telegraphTime);

        Vector3 playerPos = context.player.position + Vector3.up * heightOffset;

        Vector3 dir = Vector3.right;
        if (Random.value > 0.5f)
            dir = -dir;

        GameObject wallA = Instantiate(
            wallPrefab,
            playerPos + dir * spawnDistance,
            Quaternion.identity
        );

        GameObject wallB = Instantiate(
            wallPrefab,
            playerPos - dir * spawnDistance,
            Quaternion.identity
        );

        var a = wallA.GetComponent<WallTrapBehaviour>();
        var b = wallB.GetComponent<WallTrapBehaviour>();

        if (a != null) a.Init(damageOnHit);
        if (b != null) b.Init(damageOnHit);

        float t = 0f;
        float duration = 1.2f;

        Vector3 startA = wallA.transform.position;
        Vector3 startB = wallB.transform.position;

        while (t < duration)
        {
            t += Time.deltaTime;

            wallA.transform.position = Vector3.Lerp(startA, playerPos, t / duration);
            wallB.transform.position = Vector3.Lerp(startB, playerPos, t / duration);

            if (a != null) a.Activate();
            if (b != null) b.Activate();

            yield return null;
        }

        Destroy(wallA);
        Destroy(wallB);
    }
}