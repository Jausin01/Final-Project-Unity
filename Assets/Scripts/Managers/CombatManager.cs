using UnityEngine;
using System.Collections.Generic;

public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance { get; private set; }

    [SerializeField] private GameObject arenaWallPrefab;
    [SerializeField] private bool isInCombat;

    public bool IsInCombat => isInCombat;
    public int ActiveEnemyCount => activeEnemies.Count;

    private List<EnemyBase> activeEnemies = new();

    private SimpleArena currentArena;
    private EnemyBase currentEnemy;

    public EnemyBase CurrentEnemy => currentEnemy;
    public PlayerCombatDome dome;

    private PlayerATB playerATB;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void ActivateOnlyCombatEnemies(EnemyBase current)
    {
        var all = Object.FindObjectsByType<EnemyATB>();

        foreach (var atb in all)
        {
            bool isCurrent = atb.GetComponent<EnemyBase>() == current;

            atb.SetInCombat(isCurrent);

            if (isCurrent)
                CombatTimeSystem.Instance.Register(atb);
        }
    }

    public void EnterCombat(EnemyBase enemy, Vector3 centerPosition)
    {
        if (isInCombat) return;

        isInCombat = true;
        currentEnemy = enemy;

        Debug.Log("Combat Started");

        enemy.GetComponentInParent<EnemyAI>()?.EnterCombat(centerPosition);
        MusicManager.Instance.PlayCombatMusic(enemy);

        CreateArena(enemy, centerPosition);

        CombatTimeSystem.Instance.ClearAll();

        ActivateOnlyCombatEnemies(enemy);

        playerATB = FindAnyObjectByType<PlayerATB>();

        if (playerATB != null)
        {
            playerATB.SetInCombat(true);
            CombatTimeSystem.Instance.Register(playerATB);
        }

        CombatTimeSystem.Instance.StartCombat();
        dome.EnableDome();
    }

    public void ExitCombat(bool playerDied = false)
    {
        if (!isInCombat)
            return;

        EnemyBase enemyToExit = currentEnemy;

        if (enemyToExit != null)
        {
            enemyToExit.GetComponent<EnemyAI>()?.ExitCombat();

            if (playerDied)
                enemyToExit.ResetCombatState();
        }

        isInCombat = false;


        CombatTimeSystem.Instance.EndCombat();
        CombatTimeSystem.Instance.ClearAll();

        var all = Object.FindObjectsByType<EnemyATB>();
        foreach (var atb in all)
            atb.SetInCombat(false);

        if (playerATB != null)
        {
            CombatTimeSystem.Instance.Unregister(playerATB);
            playerATB.SetInCombat(false);
            playerATB = null;
        }

        currentEnemy = null;

        if (currentArena != null)
            Destroy(currentArena.gameObject);

        currentArena = null;

        foreach (var enemy in activeEnemies)
        {
            var trigger = enemy.GetComponentInChildren<EnemyCombatTrigger>();

            if (trigger != null)
                trigger.ResetTrigger();
        }

        dome.DisableDome();
        MusicManager.Instance.PlayExplorationMusic();
    }

    public void RegisterEnemy(EnemyBase enemy)
    {
        if (!activeEnemies.Contains(enemy))
            activeEnemies.Add(enemy);
    }

    public void UnregisterEnemy(EnemyBase enemy)
    {
        if (activeEnemies.Contains(enemy))
            activeEnemies.Remove(enemy);

        if (currentEnemy == enemy)
            currentEnemy = null;

        if (activeEnemies.Count == 0)
            ExitCombat();
    }

    public bool CanDealDamage()
    {
        return isInCombat && currentEnemy != null;
    }

    private void CreateArena(EnemyBase enemy, Vector3 center)
    {
        if (currentArena != null)
            Destroy(currentArena.gameObject);

        GameObject arenaObj = new GameObject("CombatArena");
        currentArena = arenaObj.AddComponent<SimpleArena>();

        currentArena.SetWallPrefab(arenaWallPrefab);

        currentArena.Create(
            center,
            enemy.ArenaRadius,
            enemy.ArenaWallCount
        );
    }

    public SimpleArena GetArena()
    {
        return currentArena;
    }
}