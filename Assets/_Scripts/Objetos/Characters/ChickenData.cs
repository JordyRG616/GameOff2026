using UnityEngine;

[CreateAssetMenu(menuName = "Data/Chicken Data")]
public class ChickenData : ScriptableObject
{
    public Sprite portrait;
    public Chicken prefab;
    [Space]
    [TextArea] public string baseDescription;
    [TextArea] public string shiftDescription;
    [TextArea] public string resourceDescription;
}
