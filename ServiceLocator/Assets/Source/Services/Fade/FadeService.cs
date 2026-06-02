using DG.Tweening;
using UnityEngine.UI;

namespace Services.Fade
{
    public class FadeService : IFadeService
    {
        public void FadeIn(Image image, float duration)
        {
            image.gameObject.SetActive(true);
            image.DOFade(1f, duration);
        }

        public void FadeOut(Image image, float duration)
        {
            image.DOFade(0f, duration).OnComplete(() => image.gameObject.SetActive(false));
        }
    }
}