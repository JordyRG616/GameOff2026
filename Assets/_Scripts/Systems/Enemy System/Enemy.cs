using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 1f;


    private void Update()
    {
        transform.position += Vector3.left * (speed * Time.deltaTime);
    }
}
