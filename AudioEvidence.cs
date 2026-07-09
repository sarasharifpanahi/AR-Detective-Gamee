// ================================================================
// AudioEvidence.cs
// وظیفه: پخش نوار صوتی بازجویی هنگام اسکن پرونده مظنون
// ================================================================
// نحوه استفاده:
//   1. این اسکریپت را روی Prefab مظنون قرار دهید
//   2. یک AudioSource کامپوننت اضافه کنید
//   3. فایل صوتی بازجویی را به audioSource.clip اختصاص دهید
// ================================================================

using UnityEngine;
using UnityEngine.Events;

public class AudioEvidence : MonoBehaviour
{
    // ---------------------------------------------------------------
    // تنظیمات Inspector
    // ---------------------------------------------------------------

    [Header("صدا")]
    [Tooltip("AudioSource که فایل صوتی را پخش می‌کند")]
    public AudioSource audioSource;

    [Tooltip("آیا صدا هنگام ظاهر شدن شیء به صورت خودکار پخش شود؟")]
    public bool playOnStart = true;

    [Header("رویدادها")]
    [Tooltip("وقتی پخش صدا شروع می‌شود")]
    public UnityEvent onAudioStarted;

    [Tooltip("وقتی پخش صدا تمام می‌شود")]
    public UnityEvent onAudioFinished;

    // ---------------------------------------------------------------
    // چرخه حیات
    // ---------------------------------------------------------------

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (playOnStart && audioSource != null)
        {
            PlayEvidence();
        }
    }

    void Update()
    {
        // تشخیص پایان پخش
        if (!audioSource.isPlaying && audioSource.clip != null)
        {
            // این بخش فقط یک بار fire می‌شود
            if (audioSource.time == 0 && !audioSource.loop)
            {
                onAudioFinished?.Invoke();
            }
        }
    }

    // ---------------------------------------------------------------
    // متدهای عمومی
    // ---------------------------------------------------------------

    public void PlayEvidence()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
            onAudioStarted?.Invoke();
            Debug.Log("🎵 پخش نوار صوتی شواهد شروع شد.");
        }
        else
        {
            Debug.LogWarning("AudioSource یا Clip تنظیم نشده است!");
        }
    }

    public void StopEvidence()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    public void PauseEvidence()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }
}
