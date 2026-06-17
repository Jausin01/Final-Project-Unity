using UnityEngine;

public class ToothProjectile : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private float damage;
    private bool active;

    public void Init(Vector3 dir, float spd, float dmg)
    {
        direction = dir.normalized;
        speed = spd;
        damage = dmg;
        active = true;

        Destroy(gameObject, 4f); 
    }

    void Update()
    {
        if (!active) return;

        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!active) return;

        var player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}