# SpriteAnimator

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2%20%7C%204.8%20%7C%204.8.1-512BD4?logo=dotnet&logoColor=white)
![Language](https://img.shields.io/badge/language-VB.NET-004B87)
![UI](https://img.shields.io/badge/UI-WinForms-0078D4)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
![Control](https://img.shields.io/badge/control-PictureBox-6A737D)
![Dependencies](https://img.shields.io/badge/NuGet%20dependencies-none-brightgreen)
![License](https://img.shields.io/badge/License-MIT-green)

<img width="681" height="306" alt="SpriteSheetControls" src="https://github.com/user-attachments/assets/ce279215-cc78-42c6-913c-cf04d717eb8e" />

[English](#english) | [فارسی](#persian)

<a id="english"></a>

## English

`SpriteAnimator` is a VB.NET WinForms control that plays horizontal sprite sheet animations. It inherits from the standard `PictureBox` and needs no third-party libraries.

### Supported frameworks

- .NET Framework 4.7.2
- .NET Framework 4.8
- .NET Framework 4.8.1

### Required references

| Assembly | Used for |
|---|---|
| `System` | Component model, timer support |
| `System.Drawing` | Images, drawing, `UITypeEditor` |
| `System.Windows.Forms` | `PictureBox`, `Timer`, `TextRenderer` |
| `System.Design` | Smart tag menu, `ControlDesigner`, `FileNameEditor` |

No NuGet packages are required. The code relies on the default project import `System.Collections.Generic`.

### Installation

1. Add `SpriteAnimator.vb` to your WinForms project or class library.
2. Add the `System.Design` reference (Add Reference > Assemblies > Framework).
3. Build the solution.
4. Drag `SpriteAnimator` from the Toolbox onto a form.

### Sprite sheet format

- All frames are placed side by side in **one row**, left to right.
- All frames have the same size, set by `FrameWidth` and `FrameHeight`.
- Frame count = sheet width ÷ `FrameWidth` (integer division). Only the first row is read.
- PNG with transparency is recommended.

### Properties

| Property | Default | Description |
|---|---|---|
| `SpriteSheet` | `Nothing` | The sprite sheet image |
| `SpriteSheetPath` | `""` | File path chosen from the smart tag (informational only) |
| `FrameWidth` | `80` | Frame width in pixels |
| `FrameHeight` | `80` | Frame height in pixels |
| `FPS` | `30` | Frames per second (1 to 1000) |
| `AutoStart` | `True` | Start playing when the control is created |
| `Loop` | `True` | Repeat the animation |
| `AnimateInDesigner` | `False` | Preview the animation in the Designer |
| `PlaceholderText` | `"Sprite Animator"` | Shown in the Designer only, while no image is loaded |
| `SizeMode` | `Zoom` | Inherited from `PictureBox` |

The default control size is 128×128.

Read-only or runtime members: `CurrentFrame`, `FrameCount` (read-only), `IsPlaying` (read-only).

### Methods and events

| Member | Description |
|---|---|
| `Play()` | Starts or resumes (needs at least 2 frames) |
| `Stop()` | Pauses on the current frame |
| `Restart()` | Plays from the first frame |
| `FrameChanged` | Raised when the timer moves to a new frame |
| `AnimationCompleted` | Raised at the end when `Loop = False` |

### Usage

**Designer:** open the smart tag (small arrow on the control), choose the sprite sheet file, then set the frame size in the Properties window. The image is embedded in the form's `.resx`, so the original file is not needed at runtime. The full path is saved in `Designer.vb`.

**Code:**

```vb
SpriteAnimator1.FrameWidth = 80
SpriteAnimator1.FrameHeight = 80
SpriteAnimator1.FPS = 30
SpriteAnimator1.SpriteSheet = My.Resources.Loading
SpriteAnimator1.Play()
```

### Notes

- When you assign `SpriteSheet` from code after the form is shown, call `Play()`.
- Do not dispose the sprite sheet while the control uses it. The control does not dispose it for you.
- Do not set `Image` directly; the animation overwrites it.
- The control uses the WinForms timer, so timing is approximate, especially at high FPS.

### Troubleshooting

| Problem | Check |
|---|---|
| Smart tag types do not compile | `System.Design` reference; target must be the full framework, not Client Profile |
| Nothing is shown | `FrameWidth` / `FrameHeight` must not exceed the sheet size |
| Image does not move | The sheet needs at least 2 frames; call `Play()` |
| Frames are cut incorrectly | Frame size must match the real size of each frame |
| Image looks blurry | Use larger source frames; check Windows DPI scaling |

---

<a id="persian"></a>

<div dir="rtl">

## فارسی

`SpriteAnimator` یک کنترل VB.NET برای WinForms است که انیمیشن‌های Sprite Sheet افقی را پخش می‌کند. این کنترل از `PictureBox` استاندارد ارث‌بری می‌کند و به هیچ کتابخانه جانبی نیاز ندارد.

### فریم‌ورک‌های پشتیبانی‌شده

- ‏.NET Framework 4.7.2
- ‏.NET Framework 4.8
- ‏.NET Framework 4.8.1

### رفرنس‌های مورد نیاز

| اسمبلی | کاربرد |
|---|---|
| `System` | مدل کامپوننت و پشتیبانی Timer |
| `System.Drawing` | تصویر، رسم و `UITypeEditor` |
| `System.Windows.Forms` | ‏`PictureBox`، ‏`Timer` و `TextRenderer` |
| `System.Design` | منوی تگ، `ControlDesigner` و `FileNameEditor` |

به هیچ پکیج NuGet نیاز نیست. کد به ایمپورت پیش‌فرض پروژه `System.Collections.Generic` متکی است.

### نصب

۱. فایل `SpriteAnimator.vb` را به پروژه WinForms یا Class Library اضافه کنید.

۲. رفرنس `System.Design` را اضافه کنید (Add Reference > Assemblies > Framework).

۳. پروژه را Build کنید.

۴. کنترل `SpriteAnimator` را از Toolbox روی فرم بکشید.

### قالب Sprite Sheet

- همه فریم‌ها در **یک ردیف** و از چپ به راست کنار هم قرار می‌گیرند.
- اندازه همه فریم‌ها یکسان است و با `FrameWidth` و `FrameHeight` تعیین می‌شود.
- تعداد فریم برابر است با عرض تصویر تقسیم بر `FrameWidth` (تقسیم صحیح). فقط ردیف اول خوانده می‌شود.
- فرمت PNG با پس‌زمینه شفاف پیشنهاد می‌شود.

### پراپرتی‌ها

| پراپرتی | پیش‌فرض | توضیح |
|---|---|---|
| `SpriteSheet` | `Nothing` | تصویر Sprite Sheet |
| `SpriteSheetPath` | `""` | آدرس فایل انتخاب‌شده از منوی تگ (فقط جهت اطلاع) |
| `FrameWidth` | `80` | عرض هر فریم (پیکسل) |
| `FrameHeight` | `80` | ارتفاع هر فریم (پیکسل) |
| `FPS` | `30` | تعداد فریم در ثانیه (۱ تا ۱۰۰۰) |
| `AutoStart` | `True` | شروع پخش هنگام ساخته شدن کنترل |
| `Loop` | `True` | تکرار انیمیشن |
| `AnimateInDesigner` | `False` | پیش‌نمایش انیمیشن در Designer |
| `PlaceholderText` | `"Sprite Animator"` | فقط در Designer و تا وقتی تصویری بارگذاری نشده |
| `SizeMode` | `Zoom` | ارث‌بری از `PictureBox` |

سایز پیش‌فرض کنترل 128×128 است.

اعضای زمان اجرا: `CurrentFrame`، و `FrameCount` و `IsPlaying` (فقط خواندنی).

### متدها و رویدادها

| عضو | توضیح |
|---|---|
| `Play()` | شروع یا ادامه پخش (حداقل ۲ فریم لازم است) |
| `Stop()` | توقف روی فریم فعلی |
| `Restart()` | پخش از اولین فریم |
| `FrameChanged` | وقتی Timer به فریم بعدی می‌رود |
| `AnimationCompleted` | در پایان انیمیشن وقتی `Loop = False` باشد |

### نحوه استفاده

**در Designer:** منوی تگ (فلش کوچک روی کنترل) را باز کنید، فایل Sprite Sheet را انتخاب کنید و اندازه فریم را در پنجره Properties تنظیم کنید. تصویر داخل `resx` فرم ذخیره می‌شود و هنگام اجرا به فایل اصلی نیاز نیست. آدرس کامل فایل در `Designer.vb` ذخیره می‌شود.

**در کد:**

```vb
SpriteAnimator1.FrameWidth = 80
SpriteAnimator1.FrameHeight = 80
SpriteAnimator1.FPS = 30
SpriteAnimator1.SpriteSheet = My.Resources.Loading
SpriteAnimator1.Play()
```

### نکات

- اگر `SpriteSheet` را بعد از نمایش فرم با کد مقداردهی کردید، `Play()` را صدا بزنید.
- تا وقتی کنترل از تصویر استفاده می‌کند آن را Dispose نکنید. خود کنترل هم آن را Dispose نمی‌کند.
- ‏`Image` را مستقیم مقداردهی نکنید، چون انیمیشن آن را بازنویسی می‌کند.
- کنترل از Timer ویندوز فرم استفاده می‌کند و زمان‌بندی آن، به‌خصوص در FPS بالا، تقریبی است.

### رفع اشکال

| مشکل | بررسی کنید |
|---|---|
| کلاس‌های منوی تگ کامپایل نمی‌شوند | رفرنس `System.Design`؛ فریم‌ورک هدف نباید Client Profile باشد |
| چیزی نمایش داده نمی‌شود | ‏`FrameWidth` و `FrameHeight` نباید از اندازه تصویر بزرگ‌تر باشند |
| تصویر حرکت نمی‌کند | تصویر حداقل ۲ فریم داشته باشد و `Play()` صدا زده شود |
| فریم‌ها اشتباه برش می‌خورند | اندازه فریم باید با اندازه واقعی هر فریم برابر باشد |
| تصویر تار است | فریم منبع بزرگ‌تر استفاده کنید و مقیاس DPI ویندوز را بررسی کنید |

</div>
