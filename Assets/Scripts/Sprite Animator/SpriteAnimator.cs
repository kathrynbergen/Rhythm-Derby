using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    protected bool isRed = true;

    [SerializeField] protected SpriteRenderer SpriteRenderer;
    [SerializeField] protected Sprite redIdleSprite;
    [SerializeField] protected Sprite blueIdleSprite;

    public void ChangeToIdleSprite()
    {
        SpriteRenderer.sprite = isRed ? redIdleSprite : blueIdleSprite;
    }

    public void SetColor(bool red)
    {
        isRed = red;
        ChangeToIdleSprite();
    }

    public void ChangeColor()
    {
        isRed = !isRed;
        ChangeToIdleSprite();
    }

    public void SwapSides()
    {
        transform.position = new Vector3(-transform.position.x, 0);
        SpriteRenderer.flipX = !SpriteRenderer.flipX;
    }
}
