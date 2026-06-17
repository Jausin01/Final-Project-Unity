using UnityEngine;

public class CombatArena : MonoBehaviour
{
    [Header("Arena Settings")]
    [SerializeField] private float radius = 8f;
    [SerializeField] private float baseRadius = 6f;
    [SerializeField] private float radiusMultiplier = 1f;

    private Transform center;
    private EnemyBase ownerEnemy;

    public float Radius => radius;
    public Vector3 Center => center.position;

    public void Initialize(EnemyBase enemy, Vector3 position)
    {
        ownerEnemy = enemy;

        float size = baseRadius * radiusMultiplier;

        radius = size;

        if (center == null)
        {
            GameObject c = new GameObject("ArenaCenter");
            center = c.transform;
        }

        center.position = position;
    }

    public bool IsInside(Vector3 position)
    {
        return Vector3.Distance(center.position, position) <= radius;
    }
}
