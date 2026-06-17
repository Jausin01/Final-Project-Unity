using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Spike Attack")]
public class SpikeAttack : EnemyAttackPattern
{
    [Header("Spike Settings")]
    public GameObject spikePrefab;
    public float damage = 15f;
    public float delayAfterSpawn = 0.3f;
    public float heightOffset = 0f;

    public override IEnumerator Execute(EnemyAttackContext context)
    {
        Debug.Log("Spike Attack preparing...");

        CombatFeedbackSystem.Instance.PlayEnemyAttack(context.enemyBase);

        yield return new WaitForSeconds(telegraphTime);

        Vector3 spawnPos = context.player.position;

        GameObject spike = Instantiate(spikePrefab, spawnPos, Quaternion.identity);

        SpikeBehaviour spikeBehaviour = spike.GetComponent<SpikeBehaviour>();
        spikeBehaviour.Init(damage);

        yield return spikeBehaviour.Rise();
    }
}