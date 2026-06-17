using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMotor motor;
    [SerializeField] private PlayerLook look;

    [Header("Stats")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Stamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaRegen = 20f;
    [SerializeField] private float staminaDrain = 30f;

    [SerializeField] private PlayerSkillController skills;

    private float currentHealth;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private float currentStamina;

    public float GetStaminaPercent() => currentStamina / maxStamina;
    public bool CanSprint => currentStamina > maxStamina * 0.3f;
    public bool HasStamina => currentStamina > 0f;

    void Awake()
    {
        currentHealth = maxHealth;
        SetPlayerActive(true);
        currentStamina = maxStamina;
    }

    void RegenStamina()
    {
        bool isSprinting = motor.IsSprinting(); 

        if (isSprinting && currentStamina > 0f)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
        }
        else
        {
            currentStamina += staminaRegen * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
    }

    void Update()
    {
        RegenStamina();
    }


    public void SetPlayerActive(bool active)
    {
        motor.SetMovementEnabled(active);
        look.SetLookEnabled(active);

        Cursor.lockState = active
            ? CursorLockMode.Locked
            : CursorLockMode.None;
    }

    public void TakeDamage(float dmg, EnemyBase source = null)
    {
        if (!CombatManager.Instance.IsInCombat)
            return;

        if (skills != null && skills.IsInvincible())
        {
            Debug.Log("Player is [TITTLE CARD]");
            return;
        }
        currentHealth -= dmg;

        if (source != null)
            CheckpointManager.Instance.SetLastKiller(source);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        Debug.Log("Player Dead");

        CombatFeedbackSystem.Instance.PlayerDied();

        CombatManager.Instance.ExitCombat(true);

        SetPlayerActive(false);

        CharacterController cc = GetComponent<CharacterController>();
        cc.enabled = false;

        transform.position = CheckpointManager.Instance.GetCheckpoint();

        cc.enabled = true;

        currentHealth = maxHealth;

        SetPlayerActive(true);
    }

    public void RestoreStamina()
    {
        currentStamina = maxStamina;
    }

    public void TakeTrueDamage(float dmg)
    {
        currentHealth -= dmg;

        if (currentHealth <= 0)
            Die();
    }
    public bool IsFullHealth()
    {
        return currentHealth >= maxHealth;
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
    }
    public float GetHealthPercent()
    {
        return Mathf.Clamp01(currentHealth / maxHealth);
    }
}
