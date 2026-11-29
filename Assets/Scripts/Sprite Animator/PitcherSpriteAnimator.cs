using UnityEngine;

public class PitcherSpriteAnimator : SpriteAnimator
{
    [SerializeField] private Sprite redWindupSprite;
    [SerializeField] private Sprite redThrowingSprite;
    [SerializeField] private Sprite blueWindupSprite;
    [SerializeField] private Sprite blueThrowingSprite;
    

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
