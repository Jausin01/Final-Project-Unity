using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private float damage;

    public void Init(Vector3 direction, float speed, float damage)
    {
        this.direction = direction.normalized;
        this.speed = speed;
        this.damage = damage;
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null)
                player.TakeDamage(damage);

            Destroy(gameObject);
        }

        if (!other.isTrigger && !other.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }
}