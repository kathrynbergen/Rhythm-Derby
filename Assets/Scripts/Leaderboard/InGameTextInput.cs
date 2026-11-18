using TMPro;
using UnityEngine;

public class InGameTextInput : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;

    public string GetText()
    {
        if (inputField != null)
        {
            return inputField.text;
        }
        return null;
    }
}
