using UnityEngine;

public class WaveProjectile : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private float damage;
    private bool canDamage;

    public void Init(Vector3 dir, float spd, float dmg)
    {
        direction = dir.normalized;
        speed = spd;
        damage = dmg;

        canDamage = true;
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDamage) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage(damage);

            Vector3 push = direction * 3f;
            player.transform.position += push;
        }
    }
}