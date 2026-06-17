using System.Collections;
using UnityEngine;

public class SpikeBehaviour : MonoBehaviour
{
    private float damage;
    private bool canDamage;

    public void Init(float dmg)
    {
        damage = dmg;
    }

    public IEnumerator Rise()
    {
        yield return new WaitForSeconds(0.1f);

        canDamage = true;

        Vector3 start = transform.position;
        Vector3 end = start + Vector3.up * 2f;

        float t = 0f;
        float duration = 0.4f;

        while (t < duration)
        {
            transform.position = Vector3.Lerp(start, end, t / duration);
            t += Time.deltaTime;
            yield return null;
        }

        transform.position = end;

        yield return new WaitForSeconds(0.2f);

        Destroy(gameObject);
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