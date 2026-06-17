using UnityEngine;

public class PlayerCombatDome : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float radius = 6f;

    [Header("Visual")]
    [SerializeField] private Renderer domeRenderer;

    [Header("Pulse")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float idleMinAlpha = 0.1f;
    [SerializeField] private float idleMaxAlpha = 0.25f;

    [SerializeField] private float activeMinAlpha = 0.4f;
    [SerializeField] private float activeMaxAlpha = 0.8f;

    private float timeCounter;
    private bool isActiveMode;

    private Material domeMaterial;

    void Start()
    {
        domeMaterial = domeRenderer.material;
        gameObject.SetActive(false); 
    }

    void SetAlpha(float alpha)
    {
        domeMaterial.SetFloat("_Alpha", alpha);
    }


    void Update()
    {
        transform.position = player.position;

        timeCounter += Time.deltaTime * pulseSpeed;

        float t = (Mathf.Sin(timeCounter) + 1f) * 0.5f;

        if (isActiveMode)
        {
            float alpha = Mathf.Lerp(activeMinAlpha, activeMaxAlpha, t);
            SetAlpha(alpha);
        }
        else
        {
            float alpha = Mathf.Lerp(idleMinAlpha, idleMaxAlpha, t);
            SetAlpha(alpha);
        }
    }

    public void EnableDome()
    {
        gameObject.SetActive(true);
        SetIdleState();
    }

    public void DisableDome()
    {
        gameObject.SetActive(false);
    }

    public void SetIdleState()
    {
        isActiveMode = false;
    }

    public void SetActiveState()
    {
        isActiveMode = true;
    }

    public bool IsEnemyInside(EnemyBase enemy)
    {
        Renderer renderer = enemy.GetComponentInChildren<Renderer>();

        if (renderer == null)
            return false;

        Vector3 closestPoint = renderer.bounds.ClosestPoint(transform.position);

        float distance = Vector3.Distance(
            transform.position,
            closestPoint
        );

        return distance <= radius;
    }
}