using System.Collections;
using UnityEngine;

public abstract class EnemyAttackPattern : ScriptableObject
{
    public float telegraphTime = 0.5f;

    public abstract IEnumerator Execute(EnemyAttackContext context);
}
