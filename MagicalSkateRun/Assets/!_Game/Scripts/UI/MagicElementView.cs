using __Game.Scripts.Magic;
using DG.Tweening;
using UnityEngine;

public class MagicElementView : MonoBehaviour
{
    public MagicType MagicType;
    public RectTransform rectTransform;
    public RectTransform Filler;

    private float _fillerStartHeight;

    public void Restart(float time)
    {
        ChangeFillerHeight(_fillerStartHeight);
        DOVirtual.Float(_fillerStartHeight, 0f, time, ChangeFillerHeight).SetEase(Ease.Linear);
    }

    private void Start()
    {
        _fillerStartHeight = rectTransform.rect.height;
        ChangeFillerHeight(0f);
    }

    private void ChangeFillerHeight(float height)
    {
        Filler.sizeDelta = new Vector2(Filler.sizeDelta.x, height);
    }
}