using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private HealthModule healthModule;
    [SerializeField] private float speed = 1f;

    public HealthModule HealthModule => healthModule;

    private void OnEnable()
    {
        healthModule.Initialize();
    }

    private void Update()
    {
        transform.position += Vector3.left * (speed * Time.deltaTime);
    }

    public void TakeDamage(float damage)
    {
        healthModule.Health -= damage;
    }
}
