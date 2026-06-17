using UnityEngine;

public class PlayerSkillController : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerMotor motor;

    private SkillData currentSkill;

    private bool invincible;
    private float invincibleTimer;

    private bool damageBoostActive;

    public void SetSkill(SkillData newSkill)
    {
        currentSkill = newSkill;
    }

    public void UseSkill()
    {
        if (currentSkill == null)
            return;

        switch (currentSkill.type)
        {
            case SkillType.Heal:
                player.Heal(currentSkill.healAmount);
                break;

            case SkillType.RiskAttack:
                UseRiskAttack();
                break;

            case SkillType.Invincibility:
                StartInvincibility();
                break;

            case SkillType.RestoreStamina:
                player.RestoreStamina();
                break;

            case SkillType.DamageBoost:
                ActivateDamageBoost();
                break;
        }
    }

    void Update()
    {
        if (invincible)
        {
            invincibleTimer -= Time.deltaTime;

            if (invincibleTimer <= 0)
                invincible = false;
        }
    }

    void UseRiskAttack()
    {
        EnemyBase enemy = CombatManager.Instance.CurrentEnemy;

        if (enemy != null)
        {
            enemy.TakeDamage(currentSkill.damageToEnemy);
        }

        player.TakeTrueDamage(currentSkill.selfDamage);
    }

    void StartInvincibility()
    {
        invincible = true;
        invincibleTimer = currentSkill.invincibleDuration;
    }

    public bool IsInvincible()
    {
        return invincible;
    }

    void ActivateDamageBoost()
    {
        damageBoostActive = true;
        Invoke(nameof(DisableBoost), 1f); // dura 1 ataque
    }

    void DisableBoost()
    {
        damageBoostActive = false;
    }

    public float ModifyDamage(float baseDamage)
    {
        if (damageBoostActive)
            return baseDamage * currentSkill.damageMultiplier;

        return baseDamage;
    }
}