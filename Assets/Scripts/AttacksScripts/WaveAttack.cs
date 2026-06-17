using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Wave Attack")]
public class WaveAttack : EnemyAttackPattern
{
    [Header("Wave Settings")]
    public GameObject wavePrefab;
    public float waveSpeed = 12f;
    public float damage = 15f;
    public float spawnOffset = 8f;

    public override IEnumerator Execute(EnemyAttackContext context)
    {
        Debug.Log("Wave Attack preparing...");

        CombatFeedbackSystem.Instance.PlayEnemyAttack(context.enemyBase);

        yield return new WaitForSeconds(telegraphTime);

        Vector3 playerPos = context.player.position;

    
        Vector3 dir = Vector3.right;

        if (Random.value > 0.5f)
            dir = Vector3.forward;

        Vector3 spawnPos = playerPos - dir * spawnOffset;

        GameObject wave = Instantiate(
            wavePrefab,
            spawnPos,
            Quaternion.LookRotation(dir)
        );

        WaveProjectile proj = wave.GetComponent<WaveProjectile>();

        if (proj != null)
        {
            proj.Init(dir, waveSpeed, damage);
        }

        yield return new WaitForSeconds(2f);

        Destroy(wave);
    }
}