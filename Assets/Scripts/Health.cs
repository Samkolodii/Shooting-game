using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float current = 100f;

    public event Action onDied;

    void Awake()
    {
        current = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        current -= damage;
        if (current > 0f)
            return;

        current = maxHealth;
        onDied?.Invoke();
    }
}
