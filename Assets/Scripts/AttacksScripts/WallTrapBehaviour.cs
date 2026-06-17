using UnityEngine;

public class WallTrapBehaviour : MonoBehaviour
{
    private float damage;
    private bool canDamage;

    public void Init(float dmg)
    {
        damage = dmg;
    }

    public void Activate()
    {
        canDamage = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDamage) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}