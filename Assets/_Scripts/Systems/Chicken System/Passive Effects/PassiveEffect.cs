using System.Collections;
using UnityEngine;

[System.Serializable]
public abstract class PassiveEffect
{
    public abstract void ApplyToChicken(Chicken chicken);
    public abstract void RemoveFromChicken(Chicken chicken);

    public virtual PassiveEffect Clone()
    {
        return null;
    }
}

public abstract class PassiveEffect<T> : PassiveEffect where T : PassiveEffect<T>
{
    public abstract T CreateClone();

    public override PassiveEffect Clone()
    {
        return CreateClone();
    }
}

[System.Serializable]
public class DamagePassive : PassiveEffect<DamagePassive>
{
    [SerializeField] private float percentage;
    [SerializeField] private float flat; 
    
    private float difference;
    
    
    public override void ApplyToChicken(Chicken chicken)
    {
        var damage = chicken.Parameters.damage;
        
        damage *= 1 + percentage;
        damage += flat;
        
        difference = damage - chicken.Parameters.damage;
        
        chicken.Parameters.damage = damage;
    }

    public override void RemoveFromChicken(Chicken chicken)
    {
        chicken.Parameters.damage -= difference;
    }

    public override DamagePassive CreateClone()
    {
        return new DamagePassive
        {
            percentage = percentage,
            flat = flat
        };
    }
}

[System.Serializable]
public class CooldownPassive : PassiveEffect<CooldownPassive>
{
    [SerializeField] private float percentage;
    [SerializeField] private float flat; 
    
    private float difference;
    
    public override void ApplyToChicken(Chicken chicken)
    {
        var cooldown = chicken.Parameters.cooldown;
        
        cooldown *= 1 - percentage;
        cooldown -= flat;
        
        difference = chicken.Parameters.cooldown - cooldown;
        
        chicken.Parameters.cooldown = cooldown;
    }

    public override void RemoveFromChicken(Chicken chicken)
    {
        chicken.Parameters.cooldown += difference;
    }

    public override CooldownPassive CreateClone()
    {
        return new CooldownPassive
        {
            percentage = percentage,
            flat = flat
        };
    }
}

[System.Serializable]
public class SwitchPassive : PassiveEffect<SwitchPassive>
{
    [SerializeField] private float cooldown;
    
    private bool running = false;
    
    
    public override void ApplyToChicken(Chicken chicken)
    {
        running = true;
        chicken.StartCoroutine(ManageSwitch());
    }

    private IEnumerator ManageSwitch()
    {
        var time = 0f;
        
        while (running)
        {
            time += Time.deltaTime;

            if (time >= cooldown)
            {
                cooldown = 0;

                SwitchEnemy();
            }
            
            yield return null;
        }
    }

    private void SwitchEnemy()
    {
        var enemyManager = FractaManager.GetManager<EnemyManager>();
        var enemy = enemyManager.GetEnemyInFullestLane(out var index);
        
        enemyManager.SwitchEnemy(enemy, index);
    }

    public override void RemoveFromChicken(Chicken chicken)
    {
        running = false;
    }

    public override SwitchPassive CreateClone()
    {
        return new SwitchPassive
        {
            cooldown = cooldown
        };
    }
}

[System.Serializable]
public class AoePassive : PassiveEffect<AoePassive>
{
    
    
    public override void ApplyToChicken(Chicken chicken)
    {
        chicken.SetAoEActive(true);
    }

    public override void RemoveFromChicken(Chicken chicken)
    {
        chicken.SetAoEActive(false);
    }

    public override AoePassive CreateClone()
    {
        return new AoePassive();
    }
}

[System.Serializable]
public class BurnPassive : PassiveEffect<BurnPassive>
{
    [SerializeField] private float burnDuration;
    
    
    public override void ApplyToChicken(Chicken chicken)
    {
        chicken.OnEnemyHit.Enlist(ApplyBurn);
    }

    private void ApplyBurn(Enemy enemy)
    {
        enemy.HealthModule.ReceiveBurn(burnDuration);
    }

    public override void RemoveFromChicken(Chicken chicken)
    {
        chicken.OnEnemyHit.Delist(ApplyBurn);
    }

    public override BurnPassive CreateClone()
    {
        return new BurnPassive
        {
            burnDuration = burnDuration
        };
    }
}