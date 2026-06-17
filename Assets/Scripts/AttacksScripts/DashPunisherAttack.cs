using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Dash Punisher")]
public class DashPunisherAttack : EnemyAttackPattern
{
    [Header("Dash Settings")]
    public float dashSpeed = 18f;
    public float dashDuration = 0.6f;
    public float damage = 25f;
    public float hitRadius = 1.5f;

    [Header("Telegraph")]
    public float warningTime = 0.8f;

    public override IEnumerator Execute(EnemyAttackContext context)
    {
        Debug.Log("Dash Punisher!");

        CombatFeedbackSystem.Instance.PlayEnemyAttack(context.enemyBase);

        yield return new WaitForSeconds(telegraphTime);

        Transform boss = context.enemy;
        Transform player = context.player;

        Vector3 startPos = boss.position;

        Vector3 dir = (player.position - boss.position);
        dir.y = 0;
        dir.Normalize();

        Vector3 dashTarget = player.position;
        dashTarget.y = boss.position.y;

        float t = 0f;

        while (t < dashDuration)
        {
            t += Time.deltaTime;

            boss.position = Vector3.Lerp(startPos, dashTarget, t / dashDuration);

            Collider[] hits = Physics.OverlapSphere(boss.position, hitRadius);

            foreach (var hit in hits)
            {
                var pc = hit.GetComponentInParent<PlayerController>();

                if (pc != null)
                {
                    pc.TakeDamage(damage);
                    t = dashDuration;
                    break;
                }
            }

            yield return null;
        }

        Vector3 retreatDir = (startPos - boss.position).normalized;
        float retreatTime = 0.3f;

        float r = 0f;
        Vector3 retreatStart = boss.position;
        Vector3 retreatEnd = boss.position + retreatDir * 2f;

        while (r < retreatTime)
        {
            r += Time.deltaTime;
            boss.position = Vector3.Lerp(retreatStart, retreatEnd, r / retreatTime);
            yield return null;
        }
    }
}