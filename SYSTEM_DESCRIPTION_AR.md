# الوصف الفني والوظيفي لنظام HisMed

> وثيقة مرجعية مبنية على الكود الموجود فعليًا في مشروعي الـBackend والـFrontend بتاريخ 12 ديسمبر 2026. توضح الوثيقة ما هو منفذ حاليًا، وتفصل بينه وبين الأجزاء التجريبية أو المخطط لها.

## 1. نظرة عامة

**HisMed** هو نظام معلومات مستشفى (Hospital Information System - HIS) لإدارة البيانات التشغيلية والطبية الأساسية للمنشأة الصحية. يجمع النظام في واجهة واحدة إدارة المرضى، الأطباء، الفروع، التخصصات، جداول الأطباء، الاستثناءات، المواعيد، المستخدمين، الأدوار، الزيارات الطبية، التشخيصات والوصفات.

النظام مكوّن من مشروعين منفصلين:

| الجزء | المسار | الوظيفة |
|---|---|---|
| Backend | `C:\GithupSource\His\HisMed` | REST API، قواعد العمل، المصادقة، الوصول إلى SQL Server والاختبارات |
| Frontend | `C:\GithupSource\His\HisMedFront` | واجهة Angular، الشاشات، إدارة الحالة، الترجمة والتواصل مع الـAPI |

البنية العامة أثناء التطوير:

```text
المستخدم / المتصفح
        |
        v
Angular Frontend - http://localhost:4600
        |
        | HTTP + JSON + Bearer JWT
        v
ASP.NET Core API - http://localhost:5236
                    https://localhost:7294
        |
        v
Application / Domain / Infrastructure
        |
        v
Microsoft SQL Server - Database: HisMed
```

## 2. أهداف النظام

- إنشاء ملف موحد للمريض مع رقم طبي MRN وبيانات الاتصال والعناوين والتأمين والمرفقات.
- إدارة بيانات الأطباء وربطهم بالتخصصات والفروع والمرفقات.
- تعريف جداول عمل الأطباء وأيام وساعات العمل والاستثناءات والإجازات.
- حجز المواعيد وعرضها في قائمة أو تقويم، وتعديلها وإلغاؤها.
- تسجيل الزيارات السريرية وربط التشخيصات والوصفات بها.
- إدارة المستخدمين والأدوار والبيانات المرجعية للنظام.
- دعم العربية والإنجليزية واتجاهي RTL وLTR.
- توفير API موحد يمكن ربطه لاحقًا بأنظمة صحية وخدمات خارجية.

## 3. التقنية المستخدمة

### Backend

| التقنية | الاستخدام |
|---|---|
| .NET 10 / ASP.NET Core | بناء REST API وتشغيل الـMiddleware |
| Entity Framework Core 10 | ORM، العلاقات، Migrations والوصول إلى SQL Server |
| Microsoft SQL Server | قاعدة البيانات الرئيسية |
| MediatR | فصل الطلبات والأوامر عن طبقة العرض |
| FluentValidation | التحقق من صحة مدخلات الـAPI |
| AutoMapper | التحويل بين Entities وDTOs |
| JWT Bearer | المصادقة وتأمين غالبية نقاط النهاية |
| Swagger / OpenAPI | استكشاف وتجربة الـAPI |
| Health Checks | فحص التطبيق واتصال قاعدة البيانات |
| xUnit ومشروعات اختبارات منفصلة | Unit، Integration وArchitecture Tests |

### Frontend

| التقنية | الاستخدام |
|---|---|
| Angular 19.2 | تطبيق الويب الرئيسي بنمط Standalone Components وLazy Loading |
| TypeScript 5.8 / RxJS | منطق الواجهة والتدفقات غير المتزامنة |
| NgRx Signals | إدارة حالة الوحدات |
| Angular Material وBootstrap 5 | المكونات والتنسيق والاستجابة للشاشات |
| FullCalendar | تقويم المواعيد |
| ng-select وflatpickr | القوائم واختيار التواريخ والأوقات |
| ngx-toastr | رسائل النجاح والخطأ |
| ng-apexcharts | الرسوم البيانية المتاحة بالقالب |
| FilePond | مكونات رفع الملفات |
| Leaflet | دعم الخرائط عند استخدامها |

## 4. معمارية الـBackend

الحل `HIS.Solution.sln` عبارة عن Modular Monolith من ثلاثة أجزاء:

### src/Hosts/HIS.Api

نقطة الدخول الوحيدة للنظام، وتحتوي على:

- `Program.cs`: تسجيل الـModules وDependency Injection.
- JWT Authentication وAuthorization وCORS وSwagger وHealth Checks.
- Global Exception Middleware وتوحيد استجابات الأخطاء.
- الـMigrations، وتطبيق المعلق منها ثم Seed Data كل Module تلقائيًا عند بدء التشغيل.

### src/BuildingBlocks

- `HIS.SharedKernel`: `BaseEntity` الذي يضيف لكل سجل `Oid` وحقول الإنشاء والتعديل والحذف المنطقي، وأنواع Result/Error.
- `HIS.Contracts`: ‏`ApiResponse` ونماذج الاستعلام والصفحات والفرز والتصفية.
- `HIS.Application.Common`: الاستثناءات المشتركة والتحقق قبل الـHandlers وواجهات الوصول للبيانات.
- `HIS.Infrastructure.Common`: ‏`HISDbContext` المشترك و`BaseRepository` وأدوات تسجيل الـModules.

### src/Modules

كل Module مقسم إلى `Domain` و`Application` و`Contracts` و`Infrastructure`:

| Module | المسؤولية |
|---|---|
| Core | الدول والمدن والعملات (غير موصول بنقاط API بعد) |
| Localization | لغة الـAPI ورسائله (Contracts وInfrastructure فقط) |
| ReferenceData | القوائم المرجعية AppLookup |
| Security | الأدوار والصلاحيات |
| Identity | المستخدمون وتسجيل الدخول وJWT |
| Organization | الفروع والتخصصات |
| Patients | المرضى والعناوين وجهات الاتصال والتأمين والمرفقات |
| Practitioners | الأطباء وفروعهم ومرفقاتهم |
| Scheduling | جداول الأطباء والاستثناءات والمواعيد |
| Clinical | الزيارات والتشخيصات والوصفات وICD |

- `Domain`: الكيانات، ولا يعتمد على EF Core أو HTTP.
- `Application`: Commands وQueries ومعالجات MediatR وValidators وMapping profiles.
- `Contracts`: DTOs والواجهات التي تستخدمها الوحدات الأخرى.
- `Infrastructure`: Repositories وتهيئة الجداول والخدمات والـControllers أو Minimal Endpoints.

الـModule لا يستخدم Module آخر إلا عبر `Contracts`. التفاصيل والاستثناءات الانتقالية في [`docs/architecture.md`](docs/architecture.md).

### دورة الطلب

```text
Controller / Minimal Endpoint -> MediatR Command/Query -> Handler -> Repository -> EF Core -> SQL Server
     ^                                                              |
     +-------------------- ApiResponse / DTO ------------------------+
```

## 5. معمارية الـFrontend

الواجهة تطبيق Angular مستقل يعتمد على:

- Standalone Components بدل الاعتماد الكامل على NgModules.
- Lazy-loaded routes لتحميل الوحدة عند فتحها فقط.
- Services للتواصل مع الـAPI.
- Signal Stores لبعض بيانات الوحدات.
- Layout رئيسي يحتوي على Header وSidebar وFooter والتنبيهات والـLoader.
- مسارين للتصميم: Full Layout للشاشات الداخلية وContent Layout للصفحات العامة والخاصة.
- حفظ جلسة المستخدم واللغة في `localStorage`.

أهم المسارات:

| المسار | الشاشة |
|---|---|
| `/login` | تسجيل الدخول |
| `/dashboard` | لوحة المعلومات |
| `/patients` | قائمة المرضى |
| `/patients/create` | إضافة مريض |
| `/doctors` | إدارة الأطباء |
| `/doctors/schedules` | جداول الأطباء |
| `/doctors/exceptions` | استثناءات الجداول |
| `/hospital` | الصفحة الرئيسية لإدارة المستشفى |
| `/hospital/branches` | الفروع |
| `/hospital/specialities` | التخصصات |
| `/hospital/appointments` | قائمة وتقويم المواعيد |
| `/hospital/appointments/create` | إنشاء موعد |
| `/users` | المستخدمون |
| `/looks-up` | البيانات المرجعية |

## 6. الوحدات الوظيفية المنفذة

### 6.1 المصادقة والجلسات

- تسجيل الدخول باسم المستخدم وكلمة المرور.
- تسجيل مستخدم جديد من خلال الـAPI.
- إصدار Access Token وRefresh Token.
- تجديد الجلسة باستخدام Refresh Token.
- تسجيل الخروج وإبطال بيانات الجلسة محليًا.
- تخزين التوكن وبيانات المستخدم وتاريخ الانتهاء في `localStorage` بالواجهة.
- إرسال التوكن في `Authorization: Bearer <token>` إلى نقاط النهاية المحمية.
- التحقق من Issuer وAudience والتوقيع ومدة صلاحية JWT في الباك.

### 6.2 المستخدمون والأدوار

- إضافة وعرض وتعديل وحذف المستخدمين.
- البحث والتصفية والصفحات في قائمة المستخدمين.
- ربط المستخدم بدور وظيفي.
- إدارة تعريفات الأدوار.

ملاحظة أمنية: وجود كيان Role وربطه بالمستخدم لا يعني أن صلاحيات دقيقة لكل شاشة أو عملية مطبقة بالكامل؛ الكود الحالي يعتمد أساسًا على `[Authorize]` للتحقق من تسجيل الدخول. كما أن `RoleController` لا يحمل حاليًا `[Authorize]` على مستوى الـController، ويجب مراجعته قبل الإنتاج.

### 6.3 البيانات المرجعية Lookups

- إنشاء Lookup Master مثل الأيام أو الحالات.
- إنشاء القيم التفصيلية لكل Lookup.
- أسماء عربية وإنجليزية وقيمة Code وترتيب وحالة نشاط وقيمة افتراضية.
- استخدام القيم المرجعية في بيانات المريض والطبيب والجداول وغيرها.
- Seed Data موجود لأيام الأسبوع وحالات التوفر.

### 6.4 الفروع والتخصصات

- CRUD كامل للفروع.
- CRUD كامل للتخصصات الطبية.
- دعم البحث والصفحات والتصفية.
- ربط الأطباء والجداول والمواعيد بالفروع والتخصصات حسب نموذج البيانات.

### 6.5 المرضى

- إنشاء ملف مريض أساسي أو ملف كامل دفعة واحدة.
- توليد/استخدام رقم الملف الطبي MRN.
- عرض المريض بالمعرف أو البحث باستخدام MRN.
- تعديل بيانات المريض والحذف المنطقي.
- إدارة البيانات التابعة:
  - العناوين.
  - جهات الاتصال وأقارب المريض.
  - المرفقات.
  - بيانات شركات ووثائق التأمين.
- دعم الأسماء والحقول التي تحتاج إلى عرض عربي أو إنجليزي.

### 6.6 الأطباء

- إضافة وعرض وتعديل وحذف الطبيب.
- البحث والتصفية والصفحات.
- ربط الطبيب بفرع أو أكثر.
- إدارة مرفقات الطبيب.
- ربط الطبيب بالتخصص والحالة والبيانات المرجعية اللازمة.

### 6.7 جداول الأطباء والاستثناءات

- إنشاء جدول للطبيب وإضافة مجموعة جداول دفعة واحدة.
- تعريف تفاصيل أيام العمل وفترات البداية والنهاية.
- تعديل وحذف الجدول أو تفاصيله.
- ربط الجدول بالطبيب والفرع والتخصص والحالة.
- تعريف استثناءات مثل الإجازات أو تغيير التوفر في تاريخ محدد.
- الاستعلام عن الجداول والاستثناءات مع البحث والصفحات.
- وجود كيان لفترات الطبيب `DoctorTimeSlot` لدعم تقسيم وقت العمل إلى فتحات حجز.

### 6.8 المواعيد

- عرض جميع المواعيد من الـAPI.
- عرض تفاصيل موعد واحد.
- إنشاء موعد جديد وتعديله.
- إلغاء الموعد من خلال عملية مخصصة.
- ربط الموعد بالمريض والطبيب والفرع ونوع الزيارة والسبب والحالة.
- واجهة قائمة وتقويم باستخدام FullCalendar.
- الاستفادة من جدول الطبيب والاستثناءات عند تجهيز الأوقات المتاحة في واجهة الحجز.
- عرض بيانات الموعد بالعربية أو الإنجليزية وفق اللغة المختارة، مع fallback للاسم المتاح.

### 6.9 الزيارات والبيانات السريرية

- إنشاء وعرض Encounter يمثل زيارة/مقابلة المريض.
- ربط الزيارة بالمريض والطبيب والفرع.
- إضافة تشخيص إلى الزيارة.
- إضافة وصفة طبية إلى الزيارة.
- CRUD للتشخيصات.
- إدارة مرجع أكواد `emr_icd110` المستخدم للتشخيصات الطبية.

هذه الوحدة موجودة في الـBackend بصورة أوضح من الواجهة الحالية؛ لا توجد في مسارات الواجهة الرئيسية شاشة EMR متكاملة تغطي كل عمليات الزيارة والوصفة حتى تاريخ هذه الوثيقة.

### 6.10 لوحة المعلومات

- عرض مؤشرات مرتبطة ببيانات المرضى والأطباء والمواعيد.
- بطاقات وإحصاءات تشغيلية بتصميم Dashboard.
- أجزاء من بيانات الزيارات، إشغال الأسرة والتنبيهات السريرية ما زالت بيانات عرض تجريبية داخل الواجهة وليست كلها محسوبة من API حقيقي.
- مكتبة الرسوم متاحة، لكن بعض العروض الحالية تستخدم جدولًا مبسطًا بدل الرسم.

### 6.11 حالة النظام والمراقبة

- Swagger متاح على `/swagger` في جميع البيئات وفق الإعداد الحالي.
- فحوص حالة عامة وقاعدة البيانات.
- المسارات الرئيسية: `/api/health` و`/api/health/ready` و`/health`.
- `HealthController` يقدم أيضًا فحوصًا تفصيلية وReady وLive.
- Middleware مركزي لمعالجة الاستثناءات وإرجاع رسالة منظمة مع Trace ID.

## 7. الترجمة ودعم العربية

### الواجهة

النظام يدعم التحويل وقت التشغيل بين:

- العربية: `ar` واتجاه `rtl`.
- الإنجليزية: `en` واتجاه `ltr`.

ملفات الترجمة الأساسية موجودة في:

```text
HisMedFront/src/app/shared/i18n/ar.json
HisMedFront/src/app/shared/i18n/ar.system.json
HisMedFront/src/app/shared/i18n/en.json
```

خدمة `I18nService` مسؤولة عن:

- تغيير `lang` و`dir` على عنصر HTML.
- حفظ اللغة تحت المفتاح `his_lang` في `localStorage`.
- اختيار الاسم العربي أو الإنجليزي من بيانات الـAPI.
- تنسيق التاريخ العربي بالتقويم الميلادي والأرقام اللاتينية.
- ترجمة النصوص والـplaceholder والـtitle و`aria-label` في الشاشات القديمة.
- إتاحة Pipe للترجمة داخل القوالب.

### الـAPI

- يدعم الثقافتين `ar` و`en`.
- العربية هي الثقافة الافتراضية في الإعداد الحالي.
- يمكن تحديد اللغة من ترويسة `Accept-Language`.
- استجابات التحقق، عدم التصريح والأخطاء تستخدم Localizer.
- يوجد `/api/localization` للاستعلام عن اللغة أو ضبطها في سياق الطلب.

## 8. نموذج البيانات

### كيانات النظام والإدارة

- `SystemUser`
- `Role`
- `AppLookupMaster`
- `AppLookupDetail`
- `HospitalBranch`
- `Specialty`

### كيانات الأطباء والجداول

- `Doctor`
- `DoctorBranch`
- `DoctorAttachment`
- `DoctorScheduleMaster`
- `DoctorScheduleDetail`
- `DoctorScheduleException`
- `DoctorTimeSlot`

### كيانات المرضى

- `Patient`
- `PatientAddress`
- `PatientContact`
- `PatientAttachment`
- `PatientInsurance`

### كيانات التشغيل والملف الطبي

- `Appointment`
- `Encounter`
- `Diagnosis`
- `Prescription`
- `emr_icd110`

### العلاقات الرئيسية

```text
Role 1 -------- * SystemUser

Doctor * ------- * HospitalBranch      عبر DoctorBranch
Doctor 1 ------- * DoctorAttachment
Doctor 1 ------- * DoctorScheduleMaster
Schedule 1 ----- * DoctorScheduleDetail
Schedule/Doctor  - DoctorScheduleException

Patient 1 ------ * PatientAddress
Patient 1 ------ * PatientContact
Patient 1 ------ * PatientAttachment
Patient 1 ------ * PatientInsurance

Patient 1 ------ * Appointment * ------ 1 Doctor
Patient 1 ------ * Encounter   * ------ 1 Doctor
Encounter 1 ---- * Diagnosis
Encounter 1 ---- * Prescription
```

كل الكيانات الموروثة من `BaseEntity` تستخدم معرف `Guid`، وحقول Audit للإنشاء والتعديل، وحقول حذف منطقي. يقوم `HISDbContext.SaveChangesAsync` حاليًا بضبط وقت الإنشاء والتعديل تلقائيًا؛ تعبئة المستخدم المنشئ/المعدل ما زالت معلقة في الكود.

## 9. تصميم الـAPI

النمط العام لنقاط النهاية:

```text
GET    /api/{resource}              قائمة
GET    /api/{resource}/{id}         عنصر واحد
POST   /api/{resource}              إنشاء
PUT    /api/{resource}/{id}         تعديل
DELETE /api/{resource}/{id}         حذف
POST   /api/{resource}/query        بحث وتصفية وصفحات
```

أهم Controllers:

| Controller | الغرض |
|---|---|
| `Auth` | login، register، refresh وlogout |
| `SystemUser` | المستخدمون |
| `Role` | الأدوار |
| `AppLookup` | البيانات المرجعية |
| `HospitalBranch` | الفروع |
| `Specialty` | التخصصات |
| `Patient` | المرضى والبيانات التابعة |
| `Doctor` | الأطباء والفروع والمرفقات |
| `DoctorSchedule` | الجداول وتفاصيلها |
| `DoctorScheduleException` | الاستثناءات |
| `Appointment` | المواعيد والإلغاء |
| `Encounter` | الزيارات والتشخيص والوصفة |
| `Diagnosis` | التشخيصات |
| `EmrIcd110` | أكواد التشخيص المرجعية |
| `Localization` | لغة استجابة الـAPI |
| `Health` | فحوص الحالة |

الاستجابات تستخدم غلافًا موحدًا من نوع `ApiResponse<T>` يتضمن عادة حالة النجاح، الرسالة، البيانات، الأخطاء وTrace ID. نتائج القوائم القابلة للصفحات تستخدم نماذج Query وPaged Result للبحث والتصفية والترتيب.

تنبيه توافق: مسار البحث في `DiagnosisController` مكتوب حاليًا `qurey` في الكود، وليس `query`، ويجب عدم تغييره في عميل قائم قبل تنسيق التغيير أو إضافة مسار بديل متوافق.

## 10. تدفقات العمل الأساسية

### تسجيل الدخول

1. يدخل المستخدم اسم المستخدم وكلمة المرور في `/login`.
2. ترسل الواجهة الطلب إلى `/api/Auth/login`.
3. يتحقق الباك من المستخدم وكلمة المرور وحالة الحساب.
4. يعيد Access Token وRefresh Token وبيانات المستخدم.
5. تحفظ الواجهة الجلسة وتنتقل إلى لوحة المعلومات.
6. ترسل الطلبات التالية مع Bearer Token.

### تسجيل مريض

1. يفتح المستخدم شاشة إضافة المريض.
2. يدخل البيانات الأساسية والهوية والاتصال.
3. يمكن إنشاء ملف كامل يشمل العناوين وجهات الاتصال والمرفقات والتأمين.
4. يتحقق الباك من DTO باستخدام FluentValidation.
5. يحفظ السجل ويعيد بيانات المريض وMRN.

### إعداد طبيب للحجز

1. إنشاء الطبيب وربطه بالتخصص.
2. ربط الطبيب بالفروع التي يعمل بها.
3. إنشاء جدول رئيسي للفرع والتخصص والحالة.
4. إضافة أيام وفترات العمل.
5. إضافة الاستثناءات عند وجود إجازة أو تغيير مؤقت.
6. تستخدم شاشة المواعيد هذه البيانات لتحديد الفترات المناسبة.

### حجز موعد

1. اختيار المريض.
2. اختيار الفرع والتخصص والطبيب.
3. تحميل الجدول والاستثناءات والمواعيد القائمة.
4. اختيار التاريخ والوقت المتاح.
5. إدخال نوع الزيارة وسببها.
6. إنشاء الموعد ثم تحديث القائمة والتقويم.
7. يمكن تعديل الموعد لاحقًا أو إلغاؤه.

## 11. الإعداد والتشغيل محليًا

### المتطلبات

- .NET SDK 10.
- Node.js وإصدار npm متوافق مع Angular 19.
- SQL Server متاح محليًا أو عبر الشبكة.
- ضبط Connection String وJWT Settings في إعدادات الباك.

### تشغيل الـBackend

من داخل `C:\GithupSource\His\HisMed`:

```powershell
dotnet restore HIS.Solution.sln
dotnet run --project src/Hosts/HIS.Api --launch-profile http
```

العناوين المحلية:

- API: `http://localhost:5236`
- HTTPS profile: `https://localhost:7294`
- Swagger: `http://localhost:5236/swagger`
- Health: `http://localhost:5236/api/health`

عند التشغيل، يطبق النظام EF Core Migrations المعلقة ثم ينفذ Seed Data. لذلك يجب التأكد من صحة Connection String وصلاحيات مستخدم قاعدة البيانات قبل البدء.

### تشغيل الـFrontend

من داخل `C:\GithupSource\His\HisMedFront`:

```powershell
npm install
npm start
```

المنفذ `4600` معرف تلقائيًا داخل `angular.json`، وبالتالي يكون العنوان:

```text
http://localhost:4600
```

عنوان الـAPI في بيئة التطوير معرف في `src/environments/environment.ts` كالتالي:

```text
http://localhost:5236/api
```

في Development لا يحول الباك طلبات HTTP إلى HTTPS حتى لا يتغير Origin أو تفقد ترويسة Authorization أثناء الطلبات المحلية. سياسة CORS الحالية تسمح بكل Origins وMethods وHeaders، وهي مناسبة للتطوير فقط وتحتاج إلى تضييق في الإنتاج.

## 12. البناء والاختبارات

### Backend

```powershell
dotnet build HIS.Solution.sln
dotnet test HIS.Solution.sln
```

مشروعات الاختبار الموجودة:

- `HIS.UnitTests`
- `HIS.IntegrationTests`
- `HIS.ArchitectureTests`

### Frontend

```powershell
npm run build
npm test
```

إعداد Production Build يخرج الملفات إلى `dist/HisMedFront` مع Output Hashing. ميزانية حجم الحزمة الحالية تصل إلى 5 MB للتحذير والخطأ.

## 13. الإعدادات والأمان

- يجب عدم حفظ JWT Secret أو كلمات مرور قواعد البيانات الحقيقية في Git.
- يفضل استخدام User Secrets أثناء التطوير وEnvironment Variables أو Secret Vault في الإنتاج.
- يجب تفعيل HTTPS الإجباري في بيئة الإنتاج.
- `RequireHttpsMetadata` مضبوط حاليًا على `false` ويجب مراجعته للإنتاج.
- سياسة CORS الحالية `AllowAnyOrigin/Method/Header` يجب استبدالها بقائمة Origins محددة.
- Swagger مفعّل حاليًا في كل البيئات؛ يفضل حمايته أو تعطيله في الإنتاج العام.
- سجلات JWT الحالية تكتب جزءًا من ترويسة التوكن لأغراض التشخيص؛ يفضل إزالة ذلك في الإنتاج.
- يلزم تطبيق Authorization مبني على Roles/Policies لكل عملية حساسة بدل الاكتفاء بتسجيل الدخول.
- تخزين التوكن في `localStorage` يتطلب سياسة قوية ضد XSS وContent Security Policy مناسبة.
- الحذف المنطقي متاح في النموذج، ويجب التأكد أن كل الاستعلامات تستبعد السجلات المحذوفة بصورة موحدة.

## 14. الأجزاء غير المكتملة أو التي تحتاج تطويرًا

هذه النقاط ليست أخطاء في الوصف، بل حدود التنفيذ الحالي التي يجب معرفتها عند التخطيط:

- لا توجد واجهة EMR كاملة لكل الزيارات والتشخيصات والوصفات رغم وجود API وكيانات لها.
- بعض Widgets في Dashboard تستخدم بيانات تجريبية وليست مرتبطة بالكامل بقاعدة البيانات.
- صلاحيات Role/Policy التفصيلية غير مكتملة على مستوى كل شاشة وعملية.
- حقول `CreatedBy` و`UpdatedBy` و`DeletedBy` لا يتم ملؤها تلقائيًا من المستخدم الحالي.
- توجد بقايا خدمات Firebase من القالب في `AuthService`، بينما تسجيل الدخول الفعلي للنظام يعتمد على HIS API وJWT؛ يفضل إزالة غير المستخدم لتقليل الالتباس والحزمة.
- تكاملات NPHIES وPACS وZATCA وSMS وRSD ليست وحدات وظيفية مكتملة ظاهرة في التنفيذ الحالي، ويجب التعامل معها كخارطة طريق إلى أن تضاف خدمات واختبارات وإعدادات فعلية.
- نظام المرفقات يحتاج عند الإنتاج إلى سياسة تخزين آمنة، فحص نوع وحجم الملفات، وفحص برمجيات ضارة.
- يلزم إضافة سجلات Audit تشغيلية وتقارير ومراقبة مركزية حسب متطلبات المنشأة.

## 15. خارطة تطوير مقترحة

### أولوية عالية قبل الإنتاج

1. تضييق CORS وحماية Swagger وإجبار HTTPS.
2. إضافة Role/Policy Authorization واختبارات صلاحيات.
3. إدارة الأسرار خارج ملفات الإعدادات.
4. توحيد الحذف المنطقي وAudit للمستخدم الحالي.
5. إضافة اختبارات End-to-End لتسجيل الدخول والمريض والطبيب والحجز والإلغاء.
6. تنظيف بقايا Firebase والقالب غير المستخدمة.
7. مراجعة فهارس SQL ومنع تضارب حجز نفس الطبيب والوقت داخل Transaction على مستوى الباك.

### أولوية وظيفية لاحقة

1. استكمال واجهة Encounter/EMR.
2. إدارة الوصفات والأدوية والصيدلية.
3. التنويم والأسرة والتمريض.
4. المختبر والأشعة وربط PACS.
5. الفواتير والمطالبات والتكامل مع NPHIES.
6. تقارير تشغيلية وطبية حقيقية بدل بيانات Dashboard التجريبية.
7. رسائل تذكير المواعيد عبر SMS أو قنوات أخرى.

## 16. خريطة الملفات المهمة

### Backend

```text
HisMed/
├── HIS.Solution.sln
├── Directory.Build.props        إعدادات مشتركة لكل المشروعات
├── Directory.Packages.props     إصدارات الحزم
├── Dockerfile
├── docs/
├── src/
│   ├── Hosts/
│   │   └── HIS.Api/
│   │       ├── Program.cs
│   │       ├── Middleware/
│   │       ├── Persistence/Migrations/
│   │       └── appsettings*.json
│   ├── BuildingBlocks/
│   └── Modules/
│       └── {Module}/HIS.{Module}.{Domain|Application|Contracts|Infrastructure}/
└── tests/
    ├── HIS.UnitTests/
    ├── HIS.IntegrationTests/
    └── HIS.ArchitectureTests/
```

### Frontend

```text
HisMedFront/
├── angular.json
├── package.json
└── src/
    ├── environments/
    └── app/
        ├── authentication/
        ├── components/dashboard/
        ├── doctors/
        ├── Hospital/
        ├── management/
        ├── patients/
        └── shared/
            ├── i18n/
            ├── layouts/
            ├── services/
            └── routes/
```

## 17. مصطلحات النظام

| المصطلح | المعنى |
|---|---|
| HIS | نظام معلومات المستشفى |
| MRN | رقم الملف الطبي للمريض |
| Encounter | زيارة أو مقابلة سريرية |
| Appointment | موعد مخطط بين المريض والطبيب |
| Lookup | قيمة مرجعية قابلة للإدارة وإعادة الاستخدام |
| Schedule | جدول عمل الطبيب الدوري |
| Schedule Exception | استثناء مؤقت على جدول الطبيب |
| ICD | تصنيف معياري للتشخيصات والأمراض |
| JWT | توكن موقع للمصادقة بين الواجهة والـAPI |
| DTO | نموذج نقل بيانات لا يمثل جدول قاعدة البيانات مباشرة |
| Migration | تغيير مهيكل في مخطط قاعدة البيانات |

## 18. الخلاصة

HisMed في وضعه الحالي يوفر أساسًا عمليًا لنظام معلومات مستشفى يركز على الإدارة الأساسية للمرضى والأطباء والجداول والمواعيد، مع Backend منظم وقابل للتوسع وواجهة ثنائية اللغة. أقوى الأجزاء المنفذة حاليًا هي بيانات المرضى والأطباء والبنية الإدارية والحجز. أما الملف الطبي الكامل، الصلاحيات الدقيقة، التقارير الواقعية والتكاملات الصحية الخارجية فتحتاج إلى مراحل تطوير إضافية قبل اعتبار النظام منصة HIS إنتاجية متكاملة.
