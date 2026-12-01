using UnityEngine;
using DG.Tweening;

public class SpriteAnimator : MonoBehaviour
{
    protected bool isRed = true;

    [SerializeField] protected SpriteRenderer SpriteRenderer;
    [SerializeField] protected Sprite redIdleSprite;
    [SerializeField] protected Sprite blueIdleSprite;
    
    private Tween bobTween;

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

    public void bobCharacter()
    {
        bobTween?.Kill();
        Sequence bobSequence = DOTween.Sequence();
        
        bobSequence.Append(transform.DOScaleY(0.97f, 0.025f).SetEase(Ease.InOutSine));
        bobSequence.Append(transform.DOScaleY(1.0f, 0.5f).SetEase(Ease.InOutBounce));
        
        bobSequence.SetLoops(-1, LoopType.Yoyo);
        bobTween = bobSequence;
    }
    
    /* OLD ANIM BOB
     * .SetEase(Ease.InOutSine)
       .SetLoops(-1, LoopType.Yoyo);
     */
    void OnDestroy()
    {
        // Clean up the tween when the sprite is destroyed
        bobTween.Kill();
    }
}
