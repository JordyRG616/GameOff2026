using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Cage : DropBase
{
    [SerializeField] private float launchForce;
    

    private void Start()
    {
        var body = GetComponent<Rigidbody2D>();
        
        var force = Vector2.left + Vector2.up * Random.Range(0.5f, 2f);
        force *= launchForce;
        body.AddForce(force, ForceMode2D.Impulse);
    }


    protected override void OnClick()
    {
        var rewardManager = FractaManager.GetManager<RewardManager>();
        rewardManager.Open();
        gameObject.SetActive(false);
    }
}
