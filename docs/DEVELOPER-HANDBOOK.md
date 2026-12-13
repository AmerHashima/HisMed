# HisMed Developer Handbook | دليل مطوري HisMed

## خريطة التوثيق

| الملف | الغرض |
|---|---|
| [`../AGENTS.md`](../AGENTS.md) | تعليمات إلزامية مختصرة للـAgents والمطورين |
| [`hismed-engineering-standard-ar.md`](hismed-engineering-standard-ar.md) | معيار الجودة والأمان والتنفيذ |
| [`architecture.md`](architecture.md) | المعمارية الحالية والمستهدفة وحدود الوحدات |
| [`module-development-guide.md`](module-development-guide.md) | إنشاء Module أو نقل Feature قديم |
| [`developer-checklist.md`](developer-checklist.md) | قائمة مراجعة كل تغيير |
| [`../SYSTEM_DESCRIPTION_AR.md`](../SYSTEM_DESCRIPTION_AR.md) | الوصف الوظيفي والفني للنظام الحالي |

## هدف النظام

HisMed نظام معلومات مستشفى يدير المرضى والممارسين والجداول والمواعيد والزيارات السريرية، ويتوسع لاحقًا للمختبر والأشعة والصيدلية والتنويم والفوترة والتأمين. الخصوصية وسلامة البيانات الطبية واستمرارية الخدمة جزء من صحة الوظيفة وليست متطلبات جانبية.

## قاعدة التطوير الحالية

المشروع في فترة انتقال معماري:

- **الحالي:** Host واحد وModules مستقلة المشروعات، مع `HISDbContext` مشترك للجداول القديمة وسياقات مستقلة لـCore وSecurity وIdentity وOrganization، وبعض الـControllers (انظر القرارات الانتقالية في [`architecture.md`](architecture.md)).
- **المستهدف:** Modular Monolith وMinimal APIs وDbContext/schema لكل Module.

أي تغيير معماري لاحق يكون bounded context كاملًا، قابلًا للاختبار، ويحافظ على عقود الواجهة. لا يستعلم Module من `HISDbContext` عن كيان لا يملكه.

## مسؤولية الطبقات المستهدفة

### Domain

قواعد المجال والكيانات وValue Objects والانتقالات والأحداث. يجب أن يمكن اختباره دون قاعدة بيانات أو HTTP.

### Application

حالات الاستخدام، Commands/Queries، Handlers، Validators وواجهات التقنيات المطلوبة. ينسق العملية ولا يمتلك تفاصيل ASP.NET أو SQL Server.

### Contracts

العقود العامة المستقرة بين Modules أو مع المستهلكين: DTOs، reference interfaces وintegration events. لا يحتوي implementation.

### Infrastructure

EF Core وDbContext وmigrations والخدمات الخارجية وMinimal Endpoint mappings وتسجيل Dependency Injection.

### Hosts

يجمع Modules ويضبط middleware والمصادقة والمراقبة والتشغيل. لا يحتوي منطقًا طبيًا أو ماليًا.

## دورة تطوير Feature

1. افهم السيناريو الطبي والمستخدم والصلاحية وقبول المهمة.
2. حدد Module المالك والبيانات المرجعية القادمة من Modules أخرى.
3. عرف قواعد المجال وحالات الفشل والتزامن.
4. عرف عقد الـAPI والتوافق مع Angular.
5. نفذ Command/Query وValidator وHandler.
6. نفذ التخزين وEndpoint والسياسة.
7. أضف الاختبارات والترجمة والتوثيق.
8. راجع privacy وaudit وperformance وmigration.

## معيار النتائج والأخطاء

- Success response واضح ومتسق ولا يعرض entity داخلية.
- Validation failure يعيد الحقول والأسباب مع 400.
- عدم تسجيل الدخول 401، وعدم امتلاك الصلاحية 403.
- السجل غير الموجود 404، والتعارض المتوقع 409.
- الخطأ غير المتوقع 500 مع Trace/Correlation ID دون تفاصيل حساسة.
- لا تستخدم exception لمسار عمل متوقع مثل slot محجوز أو حالة انتقال غير مسموحة.

## التخزين

- كل Module جديد يملك schema وDbContext وmigration history.
- يستخدم UTC في التخزين مع timezone واضح للمنشأة عند حساب الجداول.
- soft delete ليس افتراضيًا لكل شيء؛ تحدد سياسة الحذف لكل aggregate طبيًا وقانونيًا.
- السجلات السريرية المعتمدة غالبًا تصحح بإضافة amendment/version لا بمحو التاريخ.
- migration الإنتاجية لها backup/rollback/forward-fix وخطة للتعامل مع البيانات القائمة.

## المصادقة والتفويض

- JWT يثبت الهوية والجلسة والسياق، ولا يعتبر body/header مصدر صلاحية.
- Permissions تسمى حسب المجال والفعل: `Patients.View`, `Scheduling.Appointments.Create`. الأكواد في `HIS.Security.Contracts/Permissions.cs` ومعها الاسم بالعربية والإنجليزية في `PermissionCatalog`.
- الواجهة تخفي ما لا يملكه المستخدم عبر `PermissionService` و`data: { permission }` في الـroute، لكن القرار دائمًا للـAPI.
- العمليات الحساسة مثل إلغاء موعد، اعتماد زيارة، تعديل تشخيص أو export لها permissions مستقلة.
- أي انتقال إلى Identity/Security المنقول من ERP يجب أن يغير المصطلحات والـseed والسياسات لتناسب المنشأة الصحية.

## التشغيل المحلي

Backend:

```powershell
Set-Location C:\GithupSource\His\HisMed
dotnet restore HIS.Solution.sln
dotnet run --project src/Hosts/HIS.Api --launch-profile http
```

Frontend:

```powershell
Set-Location C:\GithupSource\His\HisMedFront
npm install
npm start
```

العناوين الافتراضية:

- Frontend: `http://localhost:4600`
- API: `http://localhost:5236`
- Swagger: `http://localhost:5236/swagger`
- Health: `http://localhost:5236/api/health`

## استراتيجية الاختبار

- Unit: قواعد Domain وValidators وHandlers المعزولة.
- Integration: EF/SQL، endpoints، authentication، authorization وscope.
- Architecture: dependency directions وmodule ownership.
- End-to-End: login، إنشاء مريض، إعداد طبيب، الحجز، التعديل والإلغاء.
- Contract: توافق Angular وأي ERP integration.

## تعريف الاكتمال

التغيير مكتمل عندما يعمل وظيفيًا، ويحترم الملكية والصلاحيات والخصوصية، ويحافظ على التوافق أو يوثق تغييره، ويمر build والاختبارات المناسبة، وتحدث ترجمته وتوثيقه. يجب ذكر ما لم يتم التحقق منه بدل افتراض نجاحه.

