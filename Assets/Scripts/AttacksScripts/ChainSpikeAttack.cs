using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attacks/Chain Spikes")]
public class ChainSpikesAttack : EnemyAttackPattern
{
    [Header("Prefab")]
    public GameObject spikePrefab;

    [Header("Damage")]
    public float damage = 10f;

    [Header("Pattern")]
    public float radius = 4f;
    public int spikesCount = 8;
    public float delayBetweenSpikes = 0.2f;

    [Header("Spawn Settings")]
    public float spawnHeightOffset = 0.5f;

    public override IEnumerator Execute(EnemyAttackContext context)
    {
        Debug.Log("Chain Spikes!");

        CombatFeedbackSystem.Instance.PlayEnemyAttack(context.enemyBase);

        yield return new WaitForSeconds(telegraphTime);

        Vector3 center = context.player.position;

        List<ChainSpikeSegment> spikes = new();

        for (int i = 0; i < spikesCount; i++)
        {
            float angle = (360f / spikesCount) * i;

            Vector3 dir = Quaternion.Euler(0, angle, 0) * Vector3.forward;

            Vector3 pos = center + dir * radius;

            pos += Vector3.up * spawnHeightOffset;

            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);

            GameObject obj = Instantiate(spikePrefab, pos, rot);

            var spike = obj.GetComponent<ChainSpikeSegment>();

            if (spike != null)
                spike.Init(damage);

            spikes.Add(spike);

            yield return new WaitForSeconds(delayBetweenSpikes);
        }

        foreach (var s in spikes)
        {
            if (s != null)
                s.Activate();
        }
    }
}