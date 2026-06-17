using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("Enemy Info")]
    [SerializeField] private string enemyID;

    [Header("Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float arenaRadius = 6f;
    [SerializeField] private int arenaWallCount = 12;

    [Header("Drop")]
    [SerializeField] private GameObject skillPickupPrefab;
    [SerializeField] private SkillData dropSkill;

    public string EnemyID => enemyID;
    public float ArenaRadius => arenaRadius;
    public int ArenaWallCount => arenaWallCount;

    private float currentHealth;
    private bool isAlive = true;

    private void Awake()
    {
        currentHealth = maxHealth;
        isAlive = true;
    }
    public float CurrentHealthPercent
    {
        get
        {
            return Mathf.Clamp01(currentHealth / maxHealth);
        }
    }

    public void TakeDamage(float damage)
    {
        if (!CombatManager.Instance.CanDealDamage())
            return;

        if (!isAlive)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isAlive = false;

        SpawnSkillDrop();

        CombatManager.Instance.UnregisterEnemy(this);
        CombatFeedbackSystem.Instance.EnemyDied(this);

        gameObject.SetActive(false);
    }

    void SpawnSkillDrop()
    {
        if (skillPickupPrefab == null || dropSkill == null)
            return;

        Vector3 origin = transform.position;

        if (Physics.Raycast(origin + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 20f))
            origin = hit.point;

        GameObject drop = Instantiate(skillPickupPrefab, origin + Vector3.up * 0.1f, Quaternion.identity);

        SkillPickup pickup = drop.GetComponent<SkillPickup>();
        if (pickup != null)
            pickup.Init(dropSkill);
    }

    public void ResetCombatState()
    {
        currentHealth = maxHealth;
        isAlive = true;

        gameObject.SetActive(true);

        var trigger = GetComponentInChildren<EnemyCombatTrigger>();

        if (trigger != null)
            trigger.ForceReset();
    }
}