using UnityEngine;

public class EnemyCombatTrigger : MonoBehaviour
{
    private EnemyBase enemy;
    private bool hasTriggered;

    void Awake()
    {
        enemy = GetComponentInParent<EnemyBase>();
    }

    private void OnEnable()
    {
        hasTriggered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;
        if (CombatManager.Instance.IsInCombat) return;

        hasTriggered = true;

        CombatManager.Instance.EnterCombat(enemy, transform.position);

        Debug.Log($"Combat started with {enemy.name}");
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }

    public void ForceReset()
    {
        hasTriggered = false;
    }
}