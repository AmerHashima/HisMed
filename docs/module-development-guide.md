# HisMed module development guide

## إنشاء Module جديد

لا تنشئ Module لمجرد وجود جدول. الـModule يمثل bounded context بملكية وقواعد عمل مستقلة. وثق أولًا:

- الهدف والمسؤوليات.
- الكيانات التي يملكها.
- البيانات التي يقرأها من Modules أخرى.
- العقود والأحداث العامة.
- الصلاحيات.
- schema وDbContext.
- حدود المعاملة وحالات الفشل.

## هيكل المشروعات

```text
src/Modules/{Module}/
├── HIS.{Module}.Domain/
├── HIS.{Module}.Application/
├── HIS.{Module}.Contracts/
└── HIS.{Module}.Infrastructure/
```

داخل Application تنظم الملفات حسب الـfeature: `{Feature}/{Commands|Queries|Handlers|Validators}`، ومعها `Abstractions/` و`Mappings/` على مستوى الـModule. والـnamespace يطابق المسار دائمًا.

التسجيل داخل `{Module}Module.cs`:

```csharp
services.AddModuleApplication(typeof(PatientProfile).Assembly);    // MediatR + validators + mappings
services.AddModuleModel<PatientsModelConfiguration>();             // جداول الـModule في HISDbContext المشترك
services.AddModuleDbContext<CoreDbContext>(configuration, "core");    // السياق المستقل: للجداول الجديدة دائمًا
services.AddModuleSeeder<...>();                                   // اختياري
services.AddModuleControllers(typeof(PatientsModule).Assembly);    // فقط إن بقيت MVC Controllers
```

ثم سطر `Add{Module}Module()` في `Program.cs`، وإضافة المشروعات إلى `HIS.Solution.sln` تحت `src/Modules/{Module}`. إصدارات الحزم في `Directory.Packages.props` والإعدادات المشتركة في `Directory.Build.props`، فلا تكتبها في csproj. جسم أي Minimal Endpoint للإنشاء أو التعديل يتحقق منه `.ValidateBody<TDto>()`.

### Domain

- Aggregates, entities, value objects.
- Domain services عند وجود قاعدة تتجاوز entity واحدة داخل نفس المجال.
- Domain events والأخطاء.
- لا EF/HTTP/JWT/cache.

### Application

- Commands وQueries.
- Handlers وValidators.
- `I{Module}DbContext` أو interfaces المطلوبة لحالة الاستخدام.
- orchestration بدون تفاصيل تقنية خارجية.

تنظيم feature المقترح:

```text
Appointments/
├── Commands/
├── Queries/
├── Handlers/
├── Validators/
└── Abstractions/
```

### Contracts

- DTOs وعقود التكامل العامة فقط.
- Reference service interfaces عند الحاجة.
- Integration Events versioned عند تغير العقد.
- لا EF entities ولا implementation.

### Infrastructure

- Module DbContext وEF configurations وmigrations.
- تنفيذ الخدمات الخارجية والتخزين.
- Minimal API endpoint mappings.
- `Add{Module}Module` و`Map{Module}Endpoints`.

## معيار Endpoints

```text
GET    /api/v1/{resource}          قائمة بسيطة مرقمة
POST   /api/v1/{resource}/search   بحث متقدم مرقم
GET    /api/v1/{resource}/{id}     تفاصيل
POST   /api/v1/{resource}          إنشاء
PUT    /api/v1/{resource}/{id}     تعديل
DELETE /api/v1/{resource}/{id}     حذف/تعطيل حسب سياسة المجال
```

مثال mapping:

```csharp
public static class PatientEndpointMappings
{
    public static IEndpointRouteBuilder MapPatientEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/patients").WithTags("Patients");

        group.MapPost("/search", PatientEndpoints.Search)
            .RequireAuthorization("Patients.View");
        group.MapGet("/{id:guid}", PatientEndpoints.Get)
            .RequireAuthorization("Patients.View");
        group.MapPost("/", PatientEndpoints.Create)
            .RequireAuthorization("Patients.Create");

        return endpoints;
    }
}
```

## البحث والقوائم

- `GET /` و`POST /search` يعيدان نفس Page Response.
- Validator يرفض page size وfilter/sort fields غير المسموحة.
- scope ثم filter ثم count ثم sort ثم page ثم projection داخل SQL.
- `GET /{id}` يعيد التفاصيل والأبناء المسموحين فقط.
- endpoints الخاصة بالاختيار تعيد `id`, `code`, `nameAr`, `nameEn` فقط غالبًا.

## نقل Feature قديم

1. حدد entity والـAPI والـAngular consumers والاختبارات الحالية.
2. حدد Module المالك والعقود العابرة للوحدات.
3. أنشئ المشروعات والتسجيل وDbContext/schema.
4. انقل قواعد المجال وحالات الاستخدام، لا تنسخ Repository حرفيًا.
5. أضف Minimal Endpoints مع نفس العقد أو compatibility mapping.
6. انقل البيانات بمigration آمنة ومراجعة SQL.
7. شغل اختبارات الباك وبناء Angular.
8. أوقف المسار القديم بعد إثبات عدم وجود مستهلكين.
9. احذف الكود القديم في تغيير منفصل قابل للمراجعة.

## ممنوعات

- الاعتماد على Infrastructure لوحدة أخرى.
- مشاركة DbContext بين Modules الجديدة.
- Generic Repository بدل use cases وقواعد المجال.
- إرجاع EF entity من Endpoint.
- business logic داخل Endpoint أو Angular.
- migration واحدة تنقل عدة Modules بلا خطة rollback.
- نسخ Module من ERP مع Namespaces فقط دون مراجعة ملكية البيانات الطبية.

