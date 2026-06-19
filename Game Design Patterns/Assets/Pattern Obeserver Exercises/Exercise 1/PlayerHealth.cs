using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] 
    private float maxHealth = 100;
    [SerializeField] 
    private float damagePerClick = 10;

    private float _health = 100;

    public event Action<float, float> OnPlayerTookDamage;

    private void OnEnable()
    {
        _health = maxHealth;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            TakeDamage();
    }

    private void TakeDamage()
    {
        _health = Mathf.Max(0, _health - damagePerClick);
        OnPlayerTookDamage?.Invoke(_health, maxHealth);
    }
}
