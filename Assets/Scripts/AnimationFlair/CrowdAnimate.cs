using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using DG.Tweening;

public class CrowdAnimate : MonoBehaviour
{
    private bool isInWave = false;
    [SerializeField] private Transform[] crowdRowSprite = new Transform[40];
    private Vector3[] initialPositions;
    //maybe add crowd rumble if there's time

    private bool isEvenRowTurnForUp = false;
    private bool isOddRowTurnForUp = true;
    
    private void Start()
    {
        DOTween.SetTweensCapacity(5000, 500);
        
        //mark where rows need to go after wave (so they dont float up)
        initialPositions = new Vector3[crowdRowSprite.Length];
        for (int i = 0; i < crowdRowSprite.Length; i++)
        {
            initialPositions[i] = crowdRowSprite[i].localPosition;
        }
    }
    
    public void StartWave()
    {
        isInWave = true;
        
        for (int i = 0; i < crowdRowSprite.Length; i++)
        {
            crowdRowSprite[i].DOKill();
        }
        
        StartCoroutine(AnimateWave());
    }
    
    private IEnumerator AnimateWave()
    {
        for (int i = 0; i < crowdRowSprite.Length; i++)
        {
            if (crowdRowSprite[i] == null)
            {
                continue;
            }
            
            //new wave code
            Transform currentRow = crowdRowSprite[i];
            Sequence waveSeq = DOTween.Sequence();
            waveSeq.Append(currentRow.DOLocalMoveY(initialPositions[i].y + 0.25f, 0.2f).SetEase(Ease.InOutBounce));
            waveSeq.Append(currentRow.DOLocalMoveY(initialPositions[i].y, 0.2f).SetEase(Ease.InOutBounce));
            
            //old wave code
            //crowdRowSprite[i]
             //   .DOLocalMoveY(crowdRowSprite[i].localPosition.y + 0.25f, 0.2f)
               // .SetEase(Ease.InOutBounce)
              //  .SetLoops(2, LoopType.Yoyo);
            yield return new WaitForSeconds(0.05f);
            
        }
        isInWave = false;
    }
    
    public void bobRow()
    {
        if (isInWave)
        {
            return;
        }
        
        for (int i = 0; i < crowdRowSprite.Length; i++)
        {
            if (i % 2 == 0) {
                if (isEvenRowTurnForUp)
                {
                    RowBobUp(i);
                }
                else
                {
                    RowBobDown(i);
                }
            }
            else {
                if (isOddRowTurnForUp)
                {
                    RowBobUp(i);
                }
                else
                {
                    RowBobDown(i);
                }
                
            }
        }
        isEvenRowTurnForUp = !isEvenRowTurnForUp;
        isOddRowTurnForUp = !isOddRowTurnForUp;
    }

    private void RowBobDown(int rowNumber)
    {
        Transform rowToBob = crowdRowSprite[rowNumber];
        rowToBob.DOKill();
        
        Sequence bobSequence = DOTween.Sequence();
        bobSequence.Append(rowToBob.DOScaleY(1.05f, 0.05f).SetEase(Ease.InOutSine));
        bobSequence.Append(rowToBob.DOScaleY(1.07f, 0.5f).SetEase(Ease.InOutBounce));
    }
    
    private void RowBobUp(int rowNumber)
    {
        Transform rowToBob = crowdRowSprite[rowNumber];
        rowToBob.DOKill();

        Sequence bobSequence = DOTween.Sequence();
        bobSequence.Append(rowToBob.DOScaleY(1.09f, 0.05f).SetEase(Ease.InOutSine));
        bobSequence.Append(rowToBob.DOScaleY(1.07f, 0.5f).SetEase(Ease.InOutBounce));
        //bobSequence.SetLoops(-1, LoopType.Yoyo);
        // ^ ^ ^
        //Adding this loop will cause rows to bob DURING the wave, though i believe it floods memory.
        //For now, it will stay without the loop - it just means the rows will stop bobbing when a wave starts.
        //Uncomment at your own risk, same goes for RowBobDown(int rowNumber)
    }
    
    private void OnDestroy()
    {
        transform.DOKill();
        
        for (int i = 0; i < crowdRowSprite.Length; i++)
        {
            if (crowdRowSprite[i] != null)
            {
                crowdRowSprite[i].DOKill();
            }
        }
    }
}
