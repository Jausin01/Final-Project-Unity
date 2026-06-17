using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Projectile Attack")]
public class ProjectileAttack : EnemyAttackPattern
{
    public override IEnumerator Execute(EnemyAttackContext context)
    {
        yield return null;
    }
}