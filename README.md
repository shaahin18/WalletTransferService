# Wallet Transfer Service (آزمون فنی تراکنش مالی)

این پروژه یک سرویس نمونه برای **انتقال وجه بین کیف پول‌ها** است که با تمرکز بر **اتمی بودن تراکنش (Atomicity)** و **درستی در حالت همزمانی (Concurrency Safety)** پیاده‌سازی شده است.  
ذخیره‌سازی داده‌ها مطابق صورت مسئله **In-Memory** بوده و علاوه بر سرویس اصلی، یک **Web API** (با Swagger) و یک **پنل Blazor** برای دمو و مشاهده‌ی رفتار سیستم ارائه شده است.

---

## مشخصات
- **برنامه نویس و توسعه دهنده:** شاهین کشانی  
- **تکنولوژی‌ها:** .NET 8, ASP.NET Core, Blazor (Interactive Server), In-Memory Storage  
- **هدف:** پیاده‌سازی انتقال کیف پول با تضمین Atomicity و Concurrency Safety + ارائه دمو و تست‌ها

---

## ویژگی‌ها
- انتقال وجه بین دو کیف پول با امضای متد:
  - `bool Transfer(Guid fromWalletId, Guid toWalletId, decimal amount)`
- تضمین **Atomicity**: یا کل انتقال انجام می‌شود یا هیچ تغییری اعمال نمی‌شود.
- تضمین **Thread-Safety/Concurrency Safety**: در حالت استفاده همزمان چند کاربر، موجودی‌ها صحیح باقی می‌مانند.
- ذخیره‌سازی **In-Memory** (بدون DB) مطابق صورت مسئله
- ثبت تاریخچه تراکنش‌ها (Transaction Log) شامل:
  - `TransactionId`
  - وضعیت موفق/ناموفق
  - علت شکست (FailureReason)
- پنل **Blazor** (RTL/Fa) برای دمو و مشاهده:
  - لیست کیف پول‌ها
  - فرم انتقال
  - لیست تراکنش‌های اخیر
- Web API با **Swagger** برای تست سریع با Postman/Browser
- تست‌ها شامل سناریوهای موفق/ناموفق و تست همزمانی

---

## نیازمندی‌ها
- .NET SDK 8.x
- (اختیاری) Visual Studio 2022 / Rider

---

## ساختار پروژه (Clean Architecture)
پروژه با رویکرد **Clean Architecture** تفکیک شده است:

- `WalletTransferService.Domain`
  - موجودیت‌ها و قوانین اصلی دامنه (Wallet, TransactionRecord, …)
- `WalletTransferService.Application`
  - Use Case انتقال (Transfer Service)
  - Interfaceها/Abstractionها (Repositoryها و سرویس‌ها)
- `WalletTransferService.Infrastructure`
  - پیاده‌سازی In-Memory Repositoryها
  - پیاده‌سازی مکانیزم همزمانی/Locking (جزئیات زیرساختی)
- `WalletTransferService.Api`
  - Web API برای تست/دمو
  - Swagger
- `WalletTransferService.Blazor`
  - پنل Blazor جهت مشاهده و کار با سیستم (RTL/Fa)
- `WalletTransferService.Tests`
  - تست‌های واحد و تست‌های همزمانی

این تفکیک باعث می‌شود منطق اصلی (Domain/Application) مستقل از UI و زیرساخت باقی بماند و قابلیت تست و توسعه بهتر شود.

---

## منطق انتقال و قوانین دامنه
قوانین انتقال مطابق صورت مسئله:

1) اگر موجودی کیف پول مبدا کافی نباشد:
- تراکنش نباید انجام شود
- هیچ تغییری روی موجودی‌ها اعمال نمی‌شود
- خروجی متد: `false`

2) اگر موجودی کافی باشد:
- مبلغ از کیف پول مبدا کسر می‌شود
- به کیف پول مقصد اضافه می‌شود
- خروجی متد: `true`

3) ولیدیشن‌های پایه:
- مبلغ باید مثبت باشد
- مبدا و مقصد نباید یکسان باشند
- شناسه کیف پول‌ها باید وجود داشته باشد (در غیر این صورت تراکنش ناموفق ثبت می‌شود)

---

## همزمانی و اتمی بودن (Atomicity + Concurrency)
این پروژه با فرض استفاده همزمان چند کاربر طراحی شده است. در نتیجه:

- تمام عملیات حیاتی انتقال (بررسی موجودی + کسر/اضافه) در یک **بخش بحرانی (Critical Section)** انجام می‌شود.
- برای جلوگیری از Race Condition، روی کیف پول‌های درگیر قفل گرفته می‌شود.
- برای جلوگیری از Deadlock، ترتیب گرفتن قفل‌ها **ثابت** است (براساس مرتب‌سازی `WalletId`).

### محل پیاده‌سازی
- منطق انتقال در کلاس:
  - `WalletTransferService.Application.Transfer.WalletTransferService`
- اتمی بودن و کنترل همزمانی داخل متدهای:
  - `Transfer(...)` و/یا `TransferDetailed(...)`
  انجام می‌شود (بخش قفل‌گذاری و اعمال تغییرات روی موجودی‌ها در همین متدها قرار دارد).

---

## راه‌اندازی و اجرا

### 1) دریافت کد
```bash
git clone <REPO_URL>
cd WalletTransferService
```

### 2) Restore و Build (اختیاری ولی پیشنهادی)
```bash
dotnet restore
dotnet build
```

---

## اجرای پنل Blazor
پنل Blazor برای دمو و مشاهده‌ی انتقال‌ها استفاده می‌شود.

```bash
cd src/WalletTransferService.Blazor
dotnet run
```

پس از اجرا، آدرس برنامه در کنسول نمایش داده می‌شود (معمولاً مشابه):
- `https://localhost:7210/`

---

## اجرای API و Swagger
برای تست با Swagger/Postman:

```bash
cd src/WalletTransferService.Api
dotnet run
```

سپس Swagger را باز کنید (پورت دقیق در خروجی کنسول مشخص است):
- `https://localhost:<PORT>/swagger`

---

## اجرای تست‌ها
از ریشه‌ی Solution:

```bash
dotnet test
```

یا در Visual Studio:
- Test Explorer → Run All Tests

---

## Seed داده‌های اولیه
- `11111111-1111-1111-1111-111111111111` با موجودی `1000`
- `22222222-2222-2222-2222-222222222222` با موجودی `500`
- `33333333-3333-3333-3333-333333333333` با موجودی `250`

---

## رفع مشکل گواهی HTTPS (در صورت نیاز)
```bash
dotnet dev-certs https --trust
```

---
