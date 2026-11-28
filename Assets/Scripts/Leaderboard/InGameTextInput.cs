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
        // addme - text underneath button  should display "enter input first before saving"
        return null;
        
    }
}
