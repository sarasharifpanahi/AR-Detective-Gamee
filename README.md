# AR Detective Game — راهنمای نصب و راه‌اندازی
## پروژه AR4-Khu | مهلت: 15 تیر 1405

---

## ✅ مرحله ۱: نصب پکیج‌های مورد نیاز

در Unity 2022.3 LTS:

```
Window → Package Manager → + → Add by name:
  com.unity.xr.arfoundation    (5.0.7+)
  com.unity.xr.arcore          (5.0.7+)  ← Android
  com.unity.xr.arkit           (5.0.7+)  ← iOS
  com.unity.textmeshpro        (3.0.6+)
```

---

## ✅ مرحله ۲: Import این پکیج

```
Assets → Import Package → Custom Package → AR4Khu_DetectiveGame.unitypackage
```

همه آیتم‌ها را تیک بزنید و Import کنید.

---

## ✅ مرحله ۳: باز کردن صحنه

```
Assets/AR4Khu/Scenes/AR_DetectiveGame.unity
```

---

## ✅ مرحله ۴: ساخت Reference Image Library

1. در پنل Project:
   ```
   راست‌کلیک → Create → XR → Reference Image Library
   ```
   نام آن را `DetectiveImageLibrary` بگذارید.

2. هر برگه چاپی را به عنوان تصویر اضافه کنید:

   | نام دقیق در Library | برگه |
   |---|---|
   | `SuspectCard` | برگه ۱ - پرونده مظنون |
   | `EncryptedLetter` | برگه ۲ - نامه رمزگذاری‌شده |
   | `SafeMap` | برگه ۳ - نقشه گاوصندوق |

3. برای هر تصویر Physical Size = `0.21` متر تنظیم کنید.

---

## ✅ مرحله ۵: اتصال Library به ARTrackedImageManager

1. روی **AR Session Origin** در Hierarchy کلیک کنید.
2. در Inspector، `ARTrackedImageManager` را پیدا کنید.
3. `Serialized Library` را به `DetectiveImageLibrary` تنظیم کنید.

---

## ✅ مرحله ۶: ساخت Prefabها (حداقل)

برای تست سریع می‌توانید از Primitive‌های Unity استفاده کنید:

```
SuspectPrefab  → یک Cube ساده + اسکریپت AudioEvidence
LetterPrefab   → یک Plane + Canvas + اسکریپت DecryptionOverlay
SafePrefab     → یک Cube + Canvas + اسکریپت SafeController
```

---

## ✅ مرحله ۷: اتصال Prefabها به GameManager

1. روی **GameManager** در Hierarchy کلیک کنید.
2. در Inspector، `ImageTrackingManager` را ببینید.
3. سه Prefab را Drag & Drop کنید:
   - `Suspect Prefab`
   - `Letter Prefab`
   - `Safe Prefab`

---

## ✅ مرحله ۸: تنظیمات Build

```
File → Build Settings:
  Platform: Android یا iOS
  
Player Settings → Other Settings:
  Camera Usage Description: "AR Detective Game"
  Minimum API Level: Android 8.0
  
XR Plug-in Management:
  Android: ✅ ARCore
  iOS:     ✅ ARKit
```

---

## 🗂️ ساختار فایل‌ها

```
Assets/AR4Khu/
├── Scripts/
│   ├── ImageTrackingManager.cs   ← اسکریپت اصلی
│   ├── SafeController.cs          ← گاوصندوق
│   ├── TrackingLossHandler.cs     ← محو شدن
│   ├── AudioEvidence.cs           ← صدا
│   └── DecryptionOverlay.cs       ← جوهر مخفی
├── Scenes/
│   └── AR_DetectiveGame.unity     ← صحنه آماده
├── Prefabs/                       ← شما باید پر کنید
├── Materials/                     ← شما باید پر کنید
└── Resources/
```

---

## 🔑 رمز گاوصندوق

```
742
```

---

## 📧 تحویل پروژه

```
ایمیل: Djalicrt@gmail.com
مهلت: 15 تیر 1405
```
