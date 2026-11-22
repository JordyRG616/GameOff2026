using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Consumable Data", menuName = "ScriptableObjects/Consumable Data")]
public class ConsumableData : ScriptableObject
{
    public ConsumableType consumableType;
    public ConsumableTarget target;
    public int cost;
    public float percentage;
    public float duration;


    public void ApplyToChicken(Chicken chicken)
    {
        switch (consumableType)
        {
            case ConsumableType.RaiseDamage:
                chicken.StartCoroutine(RaiseDamage(chicken));
                break;
            case ConsumableType.ReduceCooldown:
                chicken.StartCoroutine(ReduceCooldown(chicken));
                break;
            case ConsumableType.ApplyBurn:
                chicken.StartCoroutine(ApplyBurn(chicken));
                break;
            case ConsumableType.SwitchCharacter:
                break;
            case ConsumableType.Bomb:
                DropBomb();
                break;
        }
    }

    private IEnumerator ReduceCooldown(Chicken chicken)
    {
        chicken.Parameters.cooldown /= 1 + percentage;
        
        yield return new WaitForSeconds(duration);
        
        chicken.Parameters.cooldown *= 1 + percentage;
    }

    public IEnumerator RaiseDamage(Chicken chicken)
    {
        chicken.Parameters.damage *= 1 + percentage;
        
        yield return new WaitForSeconds(duration);
        
        chicken.Parameters.damage /= 1 + percentage;
    }

    private IEnumerator ApplyBurn(Chicken chicken)
    {
        yield return new WaitForSeconds(duration);
    }

    private void DropBomb()
    {
    }
}

public enum ConsumableType
{
    RaiseDamage,
    ReduceCooldown,
    ApplyBurn,
    SwitchCharacter,
    Bomb
}
