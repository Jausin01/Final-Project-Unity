using System.Collections.Generic;
using UnityEngine;

public class CombatTimeSystem : MonoBehaviour
{
    public static CombatTimeSystem Instance { get; private set; }

    [SerializeField] private float timeScale = 1f;

    private List<ATBEntity> entities = new();
    private bool isRunning = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Update()
    {
        if (!isRunning) return;

        float delta = Time.deltaTime * timeScale;

        for (int i = 0; i < entities.Count; i++)
        {
            entities[i].Tick(delta);
        }
    }

    public void StartCombat() => isRunning = true;
    public void EndCombat() => isRunning = false;

    public void ClearAll()
    {
        entities.Clear();
    }

    public void Register(ATBEntity entity)
    {
        if (entity == null) return;

        if (!entities.Contains(entity))
            entities.Add(entity);
    }

    public void Unregister(ATBEntity entity)
    {
        entities.Remove(entity);
    }
}