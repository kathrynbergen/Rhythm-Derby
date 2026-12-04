using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class PopupManager : MonoBehaviour
{
    private bool isFirstHalfOfInning = true;
    [SerializeField] private Image popupImage;
    
    [SerializeField] private Sprite homeRunSprite;
    [SerializeField] private Sprite singleSprite;
    [SerializeField] private Sprite strikeSprite;

    void Start()
    {
        SetImageAlpha(0f);
    }
    public void AccuracyPopup(Accuracy accuracy)
    {
        SetImageAlpha(1f);
        switch (accuracy)
        {
            case Accuracy.HomeRun:
                popupImage.sprite = homeRunSprite;
                break;
            case Accuracy.Strike:
                popupImage.sprite = strikeSprite;
                break;
            case Accuracy.Single:
                popupImage.sprite = singleSprite;
                break;
            default:
                Debug.Log("Unknown accuracy, can't create popup for accuracy "+accuracy);
                break;
        }
    }

    public void SwapSides()
    {
        if (isFirstHalfOfInning)
        {
            FindText("PlayerOne-Text").text = "Player One (J) is currently BATTING.";
            FindText("PlayerTwo-Text").text = "Player Two (F,D) is currently PITCHING.";
        }
        else
        {
            FindText("PlayerOne-Text").text = "Player One (J,K) is currently PITCHING.";
            FindText("PlayerTwo-Text").text = "Player Two (F) is currently BATTING.";
        }

        RectTransform imageRectTransform = popupImage.rectTransform;
        Vector2 anchoredPosition = imageRectTransform.anchoredPosition;
        anchoredPosition.x *= -1f;
        imageRectTransform.anchoredPosition = anchoredPosition;
        
        isFirstHalfOfInning = !isFirstHalfOfInning;
    }
    private void SetImageAlpha(float alphaValue)
    {
        Color tempColor = popupImage.color;
        tempColor.a = alphaValue;
        popupImage.color = tempColor;
    }
    
    private TMP_Text FindText(string objectName)
    {
        foreach (TMP_Text text in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (text.gameObject.name == objectName) return text;
        }

        return null;
    }
}
