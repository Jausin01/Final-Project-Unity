using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Skill Data")]
public class SkillData : ScriptableObject
{
    public SkillType type;

    [Header("General")]
    public float cooldown = 5f;

    [Header("Heal")]
    public float healAmount;

    [Header("Risk Attack")]
    public float damageToEnemy;
    public float selfDamage;

    [Header("Invincibility")]
    public float invincibleDuration;

    [Header("Damage Boost")]
    public float damageMultiplier = 1.5f;

    [Header("Restore Stamina")]
    public bool restoreAllStamina = true;
}