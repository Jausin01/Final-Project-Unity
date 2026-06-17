using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyATB : ATBEntity
{
    [Header("References")]
    [SerializeField] private EnemyBase enemy;
    [SerializeField] private Transform firePoint;

    [Header("Attacks")]
    [SerializeField] private List<EnemyAttackPattern> attackPatterns;

    private bool isAttacking;

    protected override void OnATBReady()
    {
        Debug.Log($"ATB Enemy: {enemy.name} | ID: {enemy.GetEntityId()}");
        Debug.Log($"Current Enemy: {CombatManager.Instance.CurrentEnemy.name} | ID: {CombatManager.Instance.CurrentEnemy.GetEntityId()}");

        if (isAttacking) return;

        if (!CombatManager.Instance.IsInCombat)
            return;

        if (enemy.EnemyID != CombatManager.Instance.CurrentEnemy.EnemyID)
            return;

        StartCoroutine(AttackRoutine());
    }

    public void SetAttackPatterns(List<EnemyAttackPattern> newPatterns)
    {
        attackPatterns = newPatterns;
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        var playerObj = GameObject.FindGameObjectWithTag("Player");

        EnemyAttackContext context = new EnemyAttackContext
        {
            enemy = transform,
            player = playerObj != null ? playerObj.transform : firePoint,
            firePoint = firePoint,
            enemyBase = enemy
        };

        if (attackPatterns == null || attackPatterns.Count == 0)
        {
            Debug.LogWarning("EnemyATB: No attack patterns assigned!");
            isAttacking = false;
            yield break;
        }


        EnemyAttackPattern selected = attackPatterns[Random.Range(0, attackPatterns.Count)];

        yield return selected.Execute(context);

        ResetATB();
        isAttacking = false;
    }
}