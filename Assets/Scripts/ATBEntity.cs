using System;
using UnityEngine;

public abstract class ATBEntity : MonoBehaviour
{
    [Header("ATB Settings")]
    [SerializeField] protected float maxATB = 100f;
    [SerializeField] protected float fillRate = 10f;

    protected float currentATB;

    public bool IsReady => currentATB >= maxATB;
    public event Action OnReady;
    public float CurrentValueNormalized => Mathf.Clamp01(currentATB / maxATB);

    [SerializeField] private bool autoRegister = true;

    private bool inCombat = false;

    protected virtual void Start()
    {
        currentATB = 0f;

        if (autoRegister && CombatTimeSystem.Instance != null)
            CombatTimeSystem.Instance.Register(this);
    }

    public void SetInCombat(bool value)
    {
        inCombat = value;

        if (!value)
            ResetATB();
    }

    public void Tick(float delta)
    {
        if (!inCombat) return;

        if (IsReady) return;

        currentATB += fillRate * delta;

        if (currentATB >= maxATB)
        {
            currentATB = maxATB;
            OnReady?.Invoke();
            OnATBReady();
        }
    }

    public void ResetATB()
    {
        currentATB = 0f;
    }

    protected abstract void OnATBReady();
}