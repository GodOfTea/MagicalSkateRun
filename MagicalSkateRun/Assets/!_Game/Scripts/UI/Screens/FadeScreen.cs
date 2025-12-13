using System;
using DG.Tweening;
using UnityEngine;

namespace UI
{
    public class FadeScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private float duration = 0.9f;
        
        public event Action OnFadeIn;
        public event Action OnFadeOut;

        public void DoFade()
        {
            Sequence fadeSequence = DOTween.Sequence();
            fadeSequence.Append(_canvasGroup.DOFade(1f, duration / 2));
            fadeSequence.AppendCallback(() => OnFadeIn?.Invoke());
            fadeSequence.AppendInterval(0.1f);
            fadeSequence.Append(_canvasGroup.DOFade(0f, duration / 2));
            fadeSequence.AppendCallback(() => OnFadeOut?.Invoke());
        }
    }
}

