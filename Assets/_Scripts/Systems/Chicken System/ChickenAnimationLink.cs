using UnityEngine;
using UnityEngine.Events;

public class ChickenAnimationLink : MonoBehaviour
{
    public UnityEvent OnFire;


    public void Fire()
    {
        OnFire.Invoke();
    }
}
