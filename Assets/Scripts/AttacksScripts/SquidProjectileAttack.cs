using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Squid/Projectile Attack")]
public class SquidProjectileAttack : EnemyAttackPattern
{
    [Header("Squid Settings")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 10f;
    public float damage = 10f;

    public override IEnumerator Execute(EnemyAttackContext context)
    {
        Debug.Log("Squid preparing attack...");

        CombatFeedbackSystem.Instance.PlayEnemyAttack(context.enemyBase);

        yield return new WaitForSeconds(telegraphTime);

        Vector3 target = context.player.position;
        Vector3 dir = (target - context.firePoint.position).normalized;

        GameObject proj = Instantiate(
            projectilePrefab,
            context.firePoint.position,
            Quaternion.identity
        );

        Projectile p = proj.GetComponent<Projectile>();
        p.Init(dir, projectileSpeed, damage);
    }
}