using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Tooth Shot")]
public class ToothShotAttack : EnemyAttackPattern
{
    [Header("Tooth Settings")]
    public GameObject toothPrefab;
    public float speed = 25f;
    public float damage = 20f;
    public float spawnOffset = 1.5f;

    public override IEnumerator Execute(EnemyAttackContext context)
    {
        Debug.Log("Tooth Shot!");

        CombatFeedbackSystem.Instance.PlayEnemyAttack(context.enemyBase);
        
        yield return new WaitForSeconds(telegraphTime);

        Transform firePoint = context.firePoint;
        Transform player = context.player;

        Vector3 spawnPos = firePoint.position;

        Vector3 target = player.position;
        target.y = spawnPos.y;

        Vector3 dir = (target - spawnPos).normalized;

        GameObject tooth = Instantiate(
            toothPrefab,
            spawnPos + dir * spawnOffset,
            Quaternion.LookRotation(dir)
        );

        var proj = tooth.GetComponent<ToothProjectile>();

        if (proj != null)
            proj.Init(dir, speed, damage);

        yield return null;
    }
}