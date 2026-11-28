using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using DG.Tweening;

public class CrowdAnimate : MonoBehaviour
{
    private bool isInWave = false;
    [SerializeField] private Transform[] crowdRowSprite = new Transform[40];
    //maybe add crowd rumble if there's time
    
    public void StartWave()
    {
        isInWave = true;
        StartCoroutine(AnimateWave());
    }
    
    private IEnumerator AnimateWave()
    {
        for (int i = 0; i < crowdRowSprite.Length; i++)
        {
            crowdRowSprite[i]
                .DOLocalMoveY(crowdRowSprite[i].localPosition.y + 0.25f, 0.2f)
                .SetEase(Ease.InOutBounce)
                .SetLoops(2, LoopType.Yoyo);
            yield return new WaitForSeconds(0.05f);
        }
        isInWave = false;
    }
    
    private void OnDestroy()
    {
        transform.DOKill();
    }
}
