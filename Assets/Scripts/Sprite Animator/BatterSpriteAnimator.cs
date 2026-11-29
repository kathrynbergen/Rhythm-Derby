using UnityEngine;

public class BatterSpriteAnimator : SpriteAnimator
{
    [SerializeField] private Sprite blueDoneSwingingSprite;
    [SerializeField] private Sprite blueSwingingSprite;
    [SerializeField] private Sprite redDoneSwingingSprite;
    [SerializeField] private Sprite redSwingingSprite;
    
    public void ChangeToSwingingSprite()
    {
        if (isRed)
        {
            SpriteRenderer.sprite = redSwingingSprite;
        }
        else
        {
            SpriteRenderer.sprite = blueSwingingSprite;
        }
    }
    
    public void ChangeToDoneSwingingSprite()
    {
        if (isRed)
        {
            SpriteRenderer.sprite = redDoneSwingingSprite;
        }
        else
        {
            SpriteRenderer.sprite = blueDoneSwingingSprite;
        }
    }
    

}
