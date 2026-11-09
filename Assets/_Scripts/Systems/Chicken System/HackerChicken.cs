using UnityEngine;

public class HackerChicken : Chicken
{
    [Space]
    [SerializeField] private float freezeDuration;
    
    private EnemyManager enemyManager;


    protected override void Start()
    {
        base.Start();

        enemyManager = FractaManager.GetManager<EnemyManager>();
        OnEnemyHit.Enlist(FreezeEnemy);
    }

    private void FreezeEnemy(Enemy enemy)
    {
        enemy.SetFrozen(freezeDuration);
    }

    public override void Shift()
    {
        var enemy = enemyManager.GetRandomEnemy();
        enemy.Charm();
    }
}
