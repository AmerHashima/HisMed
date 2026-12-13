# HisMed architecture

## الهدف

المعمارية المستهدفة لـHisMed هي **Modular Monolith**: تطبيق واحد للنشر في البداية، مع وحدات مستقلة الملكية يمكن تطويرها واختبارها وفصلها مستقبلًا دون خلط نماذج البيانات.

## الهيكل الحالي

```text
src/
├── Hosts/
│   └── HIS.Api                 Program.cs, middleware, health, appsettings, migrations
├── BuildingBlocks/
│   ├── HIS.SharedKernel        BaseEntity, Result/Error, domain primitives
│   ├── HIS.Contracts           ApiResponse, Querying, IApiLocalizer
│   ├── HIS.Application.Common  exceptions, ValidationBehavior, IBaseRepository, IQueryBuilderService
│   └── HIS.Infrastructure.Common  HISDbContext, BaseRepository, module registration, BaseApiController
└── Modules/
    ├── Core/            Country, City, Currency (سياق مستقل، بلا migrations أو endpoints حتى الآن)
    ├── Localization/    /api/localization
    ├── ReferenceData/   AppLookup
    ├── Security/        Role والصلاحيات
    ├── Identity/        Auth, SystemUser
    ├── Organization/    HospitalBranch, Specialty
    ├── Patients/        Patient وبياناته التابعة
    ├── Practitioners/   Doctor, DoctorBranch, DoctorAttachment
    ├── Scheduling/      Appointment, DoctorSchedule, Exceptions, TimeSlots
    └── Clinical/        Encounter, Diagnosis, Prescription, ICD-10
```

المشروعات القديمة `HIS.Application` و`HIS.Domain` و`HIS.Infrastructure` و`src/HIS.Api` حذفت بعد نقل محتواها بالكامل. `Audit` و`HIS.Worker` مخططان ولم ينشآ بعد.

## قرارات انتقالية موثقة (ديسمبر 2026)

نُقلت الملفات كلها مرة واحدة دون تغيير routes أو شكل الـJSON أو قاعدة البيانات. ما بقي مؤقتًا:

1. **`HISDbContext` واحد مشترك.** لا يعرف أي كيان؛ كل Module يضيف جداوله عبر `IModuleModelConfiguration` ويستعلم عن كياناته هو فقط. الـmigrations في `src/Hosts/HIS.Api/Persistence/Migrations`. فصل DbContext/schema لكل Module خطوة لاحقة لها migration مستقلة.
2. **Domain يشير إلى Domain آخر في اتجاه واحد** بسبب navigation properties المستخدمة في الأسماء المعروضة. القائمة المسموحة محددة في `ModularArchitectureTests.AllowedDomainReferences` وأي إضافة لها تحتاج قرارًا هنا:

   | Module | يشير إلى Domain |
   |---|---|
   | Identity | ReferenceData, Security |
   | Patients | ReferenceData, Organization |
   | Practitioners | ReferenceData, Organization, Identity |
   | Scheduling | ReferenceData, Organization, Patients, Practitioners |
   | Clinical | Organization, Patients, Practitioners, Scheduling |

   الـnavigations العكسية (مثل `Patient.Appointments`) حذفت حتى لا تتكون دوائر.
3. **أعمدة قديمة غير مستخدمة** (`Doctors.HospitalBranchOid`, `Doctors.SpecialtyOid`, `Appointments.HospitalBranchOid`, `SystemUsers.DoctorProfileOid`) باقية كـshadow properties ليطابق النموذج قاعدة البيانات. حذفها يحتاج migration منفصلة.
4. **MVC Controllers** لم تتحول كلها إلى Minimal APIs؛ نقلت كما هي إلى `Controllers` داخل Infrastructure لكل Module.

عدا ذلك، التعامل بين الوحدات يتم عبر Contracts: `IPatientReferenceService`, `IPractitionerReferenceService`, `IRoleReferenceService`, `IIdentityReferenceService`, `ILookupReferenceService`.

## الوضع المستهدف

نفس الهيكل السابق مع `Hosts/HIS.Worker` و`Modules/Audit`، وDbContext وschema مستقلين لكل Module كما في الجدول أدناه.

كل Module يتكون عند الحاجة من:

```text
HIS.{Module}.Domain
HIS.{Module}.Application
HIS.{Module}.Contracts
HIS.{Module}.Infrastructure
```

## قاعدة الاعتماديات

```text
Domain ---------> SharedKernel
Application ----> Domain + Contracts + Application.Common
Infrastructure -> Application + Domain + Contracts + Infrastructure.Common
Host -----------> Infrastructure registrations + Contracts
Module A -------> Module B.Contracts only
```

- Domain لا يعرف EF Core أو ASP.NET أو JWT.
- Contracts لا يحتوي business implementation أو EF entities.
- Application يعرّف حالات الاستخدام والتحقق والواجهات اللازمة.
- Infrastructure يملك EF Core والخدمات الخارجية وMinimal Endpoints.
- Host هو Composition Root ولا ينفذ قواعد العمل ولا يستعلم DbContexts مباشرة.

## ملكية قاعدة البيانات

يستخدم النظام SQL Server واحدًا في البداية، مع `DbContext` وschema وmigration history لكل Module:

| Schema | DbContext | أمثلة للملكية |
|---|---|---|
| `identity` | IdentityDbContext | Users, Sessions, RefreshTokens |
| `security` | SecurityDbContext | Permissions, RolePermissions |
| `organization` | OrganizationDbContext | Facilities, Branches, Specialties |
| `reference` | ReferenceDataDbContext | Lookups, terminology |
| `patients` | PatientsDbContext | Patients and patient child data |
| `practitioners` | PractitionersDbContext | Practitioners and branch assignments |
| `scheduling` | SchedulingDbContext | Schedules, exceptions, slots, appointments |
| `clinical` | ClinicalDbContext | Encounters, diagnoses, prescriptions |
| `audit` | AuditDbContext | Audit and security events |

لا توجد Foreign Keys عابرة لملكية Module إن كانت ستربط contexts بشكل يمنع الاستقلال. تحفظ الوحدات معرف المرجع وتتحقق منه عبر Contract، مع snapshot للاسم أو الكود فقط عندما توجد حاجة تاريخية واضحة.

## دورة الطلب

```text
Minimal Endpoint
  -> Authorization policy
  -> Command / Query
  -> Validator
  -> Handler
  -> Domain behavior
  -> Module DbContext
  -> Result / API response
```

## التكامل بين الوحدات

- Query متزامن صغير: Contract interface وخدمة reference.
- أثر غير متزامن: Integration Event.
- ضمان التسليم عند العمليات الحساسة: Outbox/Inbox بعد اعتماد التنفيذ واختباره.
- يمنع نسخ entity مشتركة أو قراءة جدول الوحدة الأخرى.

## التكامل مع ERP

HisMed يملك الرعاية الطبية، بينما ERP يملك الموارد والماليات. التكامل يكون عبر API/Events/Contracts لا عبر مشاركة DbContext:

- HIS: Patient, Practitioner, Encounter, Prescription, Medical Billing rules.
- ERP: Inventory balance, Purchasing, General Ledger, HR payroll, Suppliers.
- البيانات المشتركة لها مالك واحد ومعرفات mapping عند الحاجة.

## الخطوات التالية

1. تحويل الـControllers المتبقية إلى Minimal APIs بصلاحية صريحة لكل route، Module تلو الآخر.
2. استبدال navigations العابرة للوحدات بمعرّفات وContracts.
3. DbContext وschema وmigration history لكل Module.
4. Audit module.
5. Pharmacy/Inventory وBilling/Accounting integrations.
6. إزالة `HISDbContext` المشترك بعد تفريغه.
