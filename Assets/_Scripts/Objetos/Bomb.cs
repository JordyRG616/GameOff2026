using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bomb : MonoBehaviour
{
    [SerializeField] private float radius;
    [SerializeField] private float damage;

    private Camera cam;
    private InputManager inputManager;


    private void Start()
    {
        cam = Camera.main;
        
        inputManager = FractaManager.GetManager<InputManager>();
        inputManager.OnActionConfirmed.Enlist(Deploy);
        inputManager.OnActionCancelled.Enlist(Cancel);
    }

    private void Cancel()
    {
        inputManager.OnActionConfirmed.Delist(Deploy);
        inputManager.OnActionCancelled.Delist(Cancel);
        gameObject.SetActive(false);
    }

    public void Deploy()
    {
        var enemies = Physics2D.OverlapCircleAll(transform.position, radius, LayerMask.GetMask("Enemy"));

        foreach (var enemy in enemies)
        {
            if (enemy.TryGetComponent(out HealthModule healthModule))
            {
                healthModule.Health -= damage;
            }
        }
        
        inputManager.OnActionConfirmed.Delist(Deploy);
        inputManager.OnActionCancelled.Delist(Cancel);
        gameObject.SetActive(false);
    }

    private void Update()
    {
        var mousePos = Mouse.current.position.ReadValue();
        var pos = cam.ScreenToWorldPoint(mousePos);
        pos.z = 0;
        transform.position = pos;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
