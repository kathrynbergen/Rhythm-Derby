using TMPro;
using UnityEngine;
using System.Collections;

public class PopUpSequences : MonoBehaviour
{
    [SerializeField] private PlayerData playerData;
    private bool isChangeSides = false;

    private TextMeshProUGUI InningText;
    private TextMeshProUGUI P1Text;
    private TextMeshProUGUI P2Text;
    private TextMeshProUGUI StrikesText;
    
    private void Awake()
    {
        InningText = FindTextComponent("CurrentInning-Text");
        StrikesText = FindTextComponent("Strikes-Text");
        P1Text = FindTextComponent("PlayerOne-Text"); 
        P2Text = FindTextComponent("PlayerTwo-Text"); 
    }
    
    public void StartPopUpSequence(TMP_Text PopupText)
    {
        //IF STRIKE THREE, USE CHANGESIDE TEXT INSTEAD OF STRIKE
        if (playerData.GetPlayerMissCount() == 3)
        {
            PopupText = FindText("ChangeSides-Text");
            isChangeSides = true;
        }

        StartCoroutine(PopupSequence(PopupText));
    }

    private IEnumerator PopupSequence(TMP_Text PopupTextToShow)
    {
        SetTextEnabled(false);
        
        enablePopUpText(PopupTextToShow);
        yield return new WaitForSeconds(0.1f);
        disablePopUpText(PopupTextToShow);
        yield return new WaitForSeconds(0.1f);
        enablePopUpText(PopupTextToShow);
        yield return new WaitForSeconds(0.1f);
        disablePopUpText(PopupTextToShow);
        yield return new WaitForSeconds(0.1f);
        enablePopUpText(PopupTextToShow);
        if (isChangeSides)
        {
            yield return new WaitForSeconds(2f);
            isChangeSides = false;
        }
        else
        {
            yield return new WaitForSeconds(0.75f);
        }
        disablePopUpText(PopupTextToShow);
        
        SetTextEnabled(true);
    }

    private void enablePopUpText(TMP_Text PopupTextToShow)
    {
        PopupTextToShow.gameObject.SetActive(true);
        PopupTextToShow.enabled = true;
    }
    
    private void disablePopUpText(TMP_Text PopupTextToShow)
    {
        PopupTextToShow.gameObject.SetActive(false);
        PopupTextToShow.enabled = false;
    }
    
    private void SetTextEnabled(bool enableToggle)
    {
        InningText.enabled = enableToggle;
        P1Text.enabled = enableToggle;
        P2Text.enabled = enableToggle;
        StrikesText.enabled = enableToggle;
    }
    
    //???
    private TextMeshProUGUI FindTextComponent(string objectName)
    {
        foreach (TMP_Text text in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (text.gameObject.name == objectName && text is TextMeshProUGUI tmpGui)
            {
                return tmpGui;
            }
        }
        return null;
    }
    
    private static TMP_Text FindText(string objectName)
    {
        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (text.gameObject.name == objectName) return text;
        }

        return null;
    }
}
