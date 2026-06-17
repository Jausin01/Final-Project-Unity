using UnityEngine;

public class EnemyAttackContext
{
    public Transform enemy;
    public Transform player;
    public Transform firePoint;
    public EnemyBase enemyBase;

    public float damage;
    public float projectileSpeed;

    public GameObject projectilePrefab;

    public GameObject spikePrefab;
    public GameObject wallPrefab;
}
