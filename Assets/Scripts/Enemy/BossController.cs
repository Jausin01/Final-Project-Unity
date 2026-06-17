using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [System.Serializable]
    public class Phase
    {
        public float healthThreshold;
        public List<EnemyAttackPattern> attacks;
    }

    [Header("Boss Phases")]
    public List<Phase> phases;

    private EnemyBase enemy;
    private EnemyATB atb;

    private int currentPhase;

    void Start()
    {
        enemy = GetComponent<EnemyBase>();
        atb = GetComponent<EnemyATB>();
    }

    void Update()
    {
        float hpPercent = enemy.CurrentHealthPercent;

        int newPhase = CalculatePhase(hpPercent);

        if (newPhase != currentPhase)
        {
            currentPhase = newPhase;
            ApplyPhase();
        }
    }

    int CalculatePhase(float hp)
    {
        int phase = 0;

        for (int i = 0; i < phases.Count; i++)
        {
            if (hp <= phases[i].healthThreshold)
                phase = i;
        }

        return phase;
    }

    void ApplyPhase()
    {
        if (phases == null || phases.Count == 0)
            return;

        atb.SetAttackPatterns(phases[currentPhase].attacks);
    }
}