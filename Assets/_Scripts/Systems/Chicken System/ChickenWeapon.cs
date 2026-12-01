using System;
using UnityEngine;

public class ChickenWeapon : MonoBehaviour
{
    [SerializeField] private Chicken chicken;


    private void OnParticleCollision(GameObject other)
    {
        if (other.TryGetComponent(out Enemy enemy))
        {
            var damage = chicken.Parameters.damage;
            enemy.TakeDamage(damage);
            chicken.OnEnemyHit.Fire(enemy);
        }
    }

    private void OnParticleSystemStopped()
    {
        chicken.OnParticleOver();
    }
}
