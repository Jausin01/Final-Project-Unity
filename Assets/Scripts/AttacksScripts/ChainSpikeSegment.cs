using UnityEngine;
using System.Collections;

public class ChainSpikeSegment : MonoBehaviour
{
    [Header("Damage")]
    private float damage;
    private bool active;

    [Header("Lifetime")]
    [SerializeField] private float lifeTime = 3f;

    public void Init(float dmg)
    {
        damage = dmg;
    }

    public void Activate()
    {
        active = true;

        StartCoroutine(ScaleUp());

        Destroy(gameObject, lifeTime);
    }

    IEnumerator ScaleUp()
    {
        Vector3 start = Vector3.zero;
        Vector3 end = Vector3.one;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * 5f;
            transform.localScale = Vector3.Lerp(start, end, t);
            yield return null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!active) return;

        var player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}