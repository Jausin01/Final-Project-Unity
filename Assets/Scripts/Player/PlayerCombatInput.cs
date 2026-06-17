using UnityEngine;

public class PlayerCombatInput : MonoBehaviour
{
    [SerializeField] private PlayerATB atb;
    [SerializeField] private PlayerCombatDome dome;
    [SerializeField] private PlayerLoadout loadout;
    [SerializeField] private PlayerSkillController skills;
    [SerializeField] private Transform vfxSpawnPoint;

    private bool menuOpen;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            TryOpenMenu();

        if (Input.GetKeyDown(KeyCode.Alpha1))
            ExecuteAction(PlayerActionType.Melee);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            ExecuteAction(PlayerActionType.Ranged);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            ExecuteAction(PlayerActionType.Skill);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            ExecuteAction(PlayerActionType.Item);
    }

    void TryOpenMenu()
    {
        if (!atb.CanAct())
        {
            Debug.Log("ATB not ready");
            return;
        }

        menuOpen = true;
        Time.timeScale = 0.2f;

        dome.SetActiveState();
        CombatHUD.Instance.Show();


        Debug.Log("ACTION MENU OPEN");
    }

    void ExecuteAction(PlayerActionType action)
    {
        if (!menuOpen) return;

        Debug.Log("Player selected: " + action);

        ResolveAction(action);

        atb.ConsumeAction();

        menuOpen = false;
        Time.timeScale = 1f;

        dome.SetIdleState();
        CombatHUD.Instance.Hide();

        Debug.Log("ACTION CLOSED");
    }

    void ResolveAction(PlayerActionType action)
    {
        EnemyBase enemy = CombatManager.Instance.CurrentEnemy;

        if (enemy == null)
            return;

        
        if (action == PlayerActionType.Skill)
        {
            skills.UseSkill();
            // CombatFeedbackSystem.Instance.PlayerSkillUsed();
            return;
        }

        WeaponData weapon = loadout.GetWeapon(action);

        if (weapon == null)
            return;

        bool inDome = dome.IsEnemyInside(enemy);

        float baseHitChance = weapon.accuracyBonus;

        float domeBonus = inDome ? 0.25f : -0.25f;
        float finalHitChance = Mathf.Clamp01(baseHitChance + domeBonus);

        TryHit(action, enemy, weapon.damage, finalHitChance);
    }

    void TryHit(PlayerActionType action, EnemyBase enemy, float damage, float hitChance)
    {
        if (Random.value <= hitChance)
        {
            enemy.TakeDamage(damage);

            CombatFeedbackSystem.Instance.PlayerHit(action);
            CombatFeedbackSystem.Instance.EnemyHit(enemy);

            WeaponData weapon = loadout.GetWeapon(action);

            if (action == PlayerActionType.Ranged && weapon != null && weapon.hitVFXPrefab != null)
            {
                Instantiate(weapon.hitVFXPrefab,vfxSpawnPoint != null ? vfxSpawnPoint.position : enemy.transform.position,Quaternion.identity);
            }

            Debug.Log("HIT!");
        }
        else
        {
            Debug.Log("MISS!");
            CombatFeedbackSystem.Instance.PlayerMiss();
        }
    }
}