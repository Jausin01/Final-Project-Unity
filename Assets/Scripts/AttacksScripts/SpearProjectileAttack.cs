using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Spear Projectile")]
public class SpearProjectileAttack : EnemyAttackPattern
{
    [Header("Spear Settings")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 15f;
    public float damage = 20f;

    public override IEnumerator Execute(EnemyAttackContext context)
    {
        Debug.Log("Spear Attack preparing...");

        CombatFeedbackSystem.Instance.PlayEnemyAttack(context.enemyBase);

        yield return new WaitForSeconds(telegraphTime);

        Vector3 dir = (context.player.position - context.firePoint.position).normalized;

        GameObject proj = Instantiate(
            projectilePrefab,
            context.firePoint.position,
            Quaternion.identity
        );

        Rigidbody rb = proj.GetComponent<Rigidbody>();
        rb.linearVelocity = dir * projectileSpeed;

        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
            p.Init(dir, projectileSpeed, damage);
    }
}