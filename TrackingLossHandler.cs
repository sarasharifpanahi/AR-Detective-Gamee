// ================================================================
// TrackingLossHandler.cs
// وظیفه: محو شدن تدریجی هولوگرام هنگام از دست رفتن مارکر
// ================================================================
// نحوه استفاده:
//   1. این اسکریپت را روی Canvas یا GameObject اصلی محتوا قرار دهید
//   2. آن GameObject باید یک CanvasGroup کامپوننت داشته باشد
//   3. از ARTrackedImage، این متدها را صدا بزنید:
//      - وقتی مارکر گم شد: FadeOut()
//      - وقتی مارکر پیدا شد: FadeIn()
// ================================================================

using System.Collections;
using UnityEngine;

public class TrackingLossHandler : MonoBehaviour
{
    // ---------------------------------------------------------------
    // تنظیمات Inspector
    // ---------------------------------------------------------------

    [Header("تنظیمات Fade")]
    [Tooltip("سرعت محو شدن (ثانیه)")]
    public float fadeDuration = 0.5f;

    // ---------------------------------------------------------------
    // متغیرهای خصوصی
    // ---------------------------------------------------------------

    private CanvasGroup canvasGroup;
    private Coroutine currentFadeCoroutine;

    // ---------------------------------------------------------------
    // چرخه حیات
    // ---------------------------------------------------------------

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            Debug.LogError("TrackingLossHandler نیاز به کامپوننت CanvasGroup دارد!");
        }
    }

    // ---------------------------------------------------------------
    // محو شدن (مارکر گم شد)
    // ---------------------------------------------------------------

    public void FadeOut()
    {
        // توقف هر Coroutine قبلی
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);

        currentFadeCoroutine = StartCoroutine(FadeTo(0f));
    }

    // ---------------------------------------------------------------
    // ظاهر شدن (مارکر پیدا شد)
    // ---------------------------------------------------------------

    public void FadeIn()
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);

        currentFadeCoroutine = StartCoroutine(FadeTo(1f));
    }

    // ---------------------------------------------------------------
    // نسخه فوری بدون انیمیشن
    // ---------------------------------------------------------------

    public void SetVisibleImmediate(bool visible)
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);

        canvasGroup.alpha = visible ? 1f : 0f;
    }

    // ---------------------------------------------------------------
    // Coroutine داخلی برای انیمیشن روان
    // ---------------------------------------------------------------

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);

            // استفاده از SmoothStep برای شروع و پایان نرم‌تر
            canvasGroup.alpha = Mathf.SmoothStep(startAlpha, targetAlpha, t);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        currentFadeCoroutine = null;
    }
}
