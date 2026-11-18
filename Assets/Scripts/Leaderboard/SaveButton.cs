using UnityEngine;

public class SaveButton : MonoBehaviour
{
    [SerializeField] private InGameTextInput p2TextInput;

    public void OnP2SaveButtonClicked()
    {
        if (p2TextInput == null)
        {
            Debug.Log("no input set");
            // addme - text underneath button  should display "enter input first before saving"
            return;
        }

        Debug.Log("P2 input: " + p2TextInput.GetText());
        // addme
        // text underneath button says "saved!"
        // button is locked from new input
        // add to json leaderboard file formatted correctly with their name, highest combo, and accuracy. sorted by accuracy
    }
}
