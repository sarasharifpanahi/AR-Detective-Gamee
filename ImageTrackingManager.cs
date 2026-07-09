// ================================================================
// ImageTrackingManager.cs
// نویسنده: پروژه AR4-Khu
// وظیفه: تشخیص تصاویر مارکر و نمایش Prefab سه‌بعدی مناسب روی هر برگه
// ================================================================
// نحوه استفاده:
//   1. این اسکریپت را روی یک GameObject خالی در صحنه قرار دهید
//   2. کامپوننت ARTrackedImageManager را به آن GameObject اضافه کنید
//   3. در Inspector سه Prefab را اختصاص دهید: suspectPrefab، letterPrefab، safePrefab
//   4. در Reference Image Library نام تصاویر را دقیقاً "SuspectCard"، "EncryptedLetter"، "SafeMap" بگذارید
// ================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTrackingManager : MonoBehaviour
{
    // ---------------------------------------------------------------
    // متغیرهای عمومی (در Inspector قابل تنظیم هستند)
    // ---------------------------------------------------------------

    [Header("AR Manager")]
    [Tooltip("کامپوننت ARTrackedImageManager که روی همین GameObject یا AR Session Origin است")]
    public ARTrackedImageManager trackedImageManager;

    [Header("Prefabs")]
    [Tooltip("مدل سه‌بعدی که روی برگه پرونده مظنون نمایش داده می‌شود")]
    public GameObject suspectPrefab;

    [Tooltip("مدل سه‌بعدی که روی نامه رمزگذاری شده نمایش داده می‌شود")]
    public GameObject letterPrefab;

    [Tooltip("گاوصندوق تعاملی که روی نقشه فیزیکی نمایش داده می‌شود")]
    public GameObject safePrefab;

    // ---------------------------------------------------------------
    // متغیرهای خصوصی
    // ---------------------------------------------------------------

    // دیکشنری برای نگه‌داشتن تمام اشیاء spawn شده
    // کلید: نام تصویر مارکر | مقدار: GameObject ساخته شده
    private Dictionary<string, GameObject> spawnedObjects =
        new Dictionary<string, GameObject>();

    // ---------------------------------------------------------------
    // چرخه حیات MonoBehaviour
    // ---------------------------------------------------------------

    private void OnEnable()
    {
        // اشتراک در رویداد تغییر تصاویر ردیابی‌شده
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    private void OnDisable()
    {
        // لغو اشتراک برای جلوگیری از memory leak
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    // ---------------------------------------------------------------
    // رویداد اصلی - هر بار که وضعیت مارکرها تغییر کند صدا زده می‌شود
    // ---------------------------------------------------------------

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        // مارکرهای تازه شناسایی‌شده → یک بار شیء می‌سازیم
        foreach (var image in eventArgs.added)
        {
            SpawnObject(image);
        }

        // مارکرهایی که در حال ردیابی هستند → موقعیت را به‌روز می‌کنیم
        foreach (var image in eventArgs.updated)
        {
            UpdateObject(image);
        }

        // مارکرهایی که از دید خارج شدند → شیء را حذف می‌کنیم
        foreach (var image in eventArgs.removed)
        {
            if (spawnedObjects.ContainsKey(image.referenceImage.name))
            {
                Destroy(spawnedObjects[image.referenceImage.name]);
                spawnedObjects.Remove(image.referenceImage.name);
            }
        }
    }

    // ---------------------------------------------------------------
    // ساخت شیء سه‌بعدی روی مارکر
    // ---------------------------------------------------------------

    void SpawnObject(ARTrackedImage image)
    {
        string imageName = image.referenceImage.name;

        // اگر قبلاً برای این مارکر شیء ساخته‌ایم، دوباره نسازیم
        if (spawnedObjects.ContainsKey(imageName)) return;

        GameObject prefab = null;

        // انتخاب Prefab بر اساس نام مارکر در Reference Image Library
        switch (imageName)
        {
            case "SuspectCard":      // برگه شماره ۱ - پرونده مظنون
                prefab = suspectPrefab;
                break;

            case "EncryptedLetter":  // برگه شماره ۲ - نامه رمزگذاری‌شده
                prefab = letterPrefab;
                break;

            case "SafeMap":          // برگه شماره ۳ - نقشه گاوصندوق
                prefab = safePrefab;
                break;

            default:
                Debug.LogWarning($"مارکر ناشناخته: {imageName}");
                return;
        }

        if (prefab != null)
        {
            // ساخت شیء در موقعیت و چرخش مارکر
            GameObject obj = Instantiate(
                prefab,
                image.transform.position,
                image.transform.rotation
            );

            // فرزند مارکر AR می‌شود تا با حرکت آن جابجا شود
            obj.transform.parent = image.transform;

            // ثبت در دیکشنری
            spawnedObjects.Add(imageName, obj);

            Debug.Log($"شیء '{imageName}' با موفقیت ساخته شد.");
        }
    }

    // ---------------------------------------------------------------
    // به‌روزرسانی وضعیت فعال/غیرفعال شیء
    // ---------------------------------------------------------------

    void UpdateObject(ARTrackedImage image)
    {
        string imageName = image.referenceImage.name;

        if (spawnedObjects.ContainsKey(imageName))
        {
            // فقط اگر واقعاً در حال ردیابی است نمایش داده شود
            bool isTracking = image.trackingState == TrackingState.Tracking;
            spawnedObjects[imageName].SetActive(isTracking);
        }
    }

    // ---------------------------------------------------------------
    // متد عمومی برای دریافت شیء spawn‌شده از سایر اسکریپت‌ها
    // ---------------------------------------------------------------

    public GameObject GetSpawnedObject(string markerName)
    {
        if (spawnedObjects.ContainsKey(markerName))
            return spawnedObjects[markerName];
        return null;
    }
}
