using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyTester : MonoBehaviour
{
    [SerializeField] private EnemyBase enemy;

    /*
    void Update()
    {
        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            CombatManager.Instance.EnterCombat(enemy);
        }

        if (Keyboard.current.f2Key.wasPressedThisFrame)
        {
            CombatManager.Instance.ExitCombat();
        }


        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            enemy.TakeDamage(25);
        }
    }
    */
}
