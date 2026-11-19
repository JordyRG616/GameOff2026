using System;
using TMPro;
using UnityEngine;

public class VariableDisplay : MonoBehaviour
{
    [SerializeField] private string variableName;
    [SerializeField] private TextMeshProUGUI text;
    [Space]
    [SerializeField] private string prefix;
    [SerializeField] private string suffix;

    private void Start()
    {
        GameVariables.SubscribeToVariableChanged(variableName, UpdateText);
    }

    private void UpdateText()
    {
        var variable = GameVariables.GetVariableAsString(variableName);
        var message = $"{prefix}{variable}{suffix}";
        text.text = message;
    }
}
