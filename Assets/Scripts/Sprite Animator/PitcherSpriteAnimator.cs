using UnityEngine;

public class PitcherSpriteAnimator : SpriteAnimator
{
    [SerializeField] private Sprite redWindupSprite;
    [SerializeField] private Sprite redThrowingSprite;
    [SerializeField] private Sprite blueWindupSprite;
    [SerializeField] private Sprite blueThrowingSprite;
    
    [SerializeField] private Sprite blueLongWindupSprite;
    [SerializeField] private Sprite redLongWindupSprite;


    public void ChangeToWindupSprite()
    {
        if (isRed)
        {
            SpriteRenderer.sprite = redWindupSprite;
        }
        else 
        {
            SpriteRenderer.sprite = blueWindupSprite;
        }
    }
    
    public void ChangeToLongWindupSprite()
    {
        if (isRed)
        {
            SpriteRenderer.sprite = redLongWindupSprite;
        }
        else 
        {
            SpriteRenderer.sprite = blueLongWindupSprite;
        }
    }
    
    public void ChangeToThrowingSprite()
    {
        if (isRed)
        {
            SpriteRenderer.sprite = redThrowingSprite;
        }
        else
        {
            SpriteRenderer.sprite = blueThrowingSprite;
        }
    }
    
}
