# HisMed agent instructions

هذه التعليمات ملزمة لأي Agent أو مطور يعمل داخل هذا المستودع. المرجع التفصيلي هو [`docs/hismed-engineering-standard-ar.md`](docs/hismed-engineering-standard-ar.md).

## Project context

- النظام Hospital Information System وليس ERP عامًا.
- الـBackend الحالي يعمل بـ.NET 10 ومقسم إلى `src/Hosts/HIS.Api` و`src/BuildingBlocks` و`src/Modules/{Module}`. لا توجد طبقات عامة خارج الـModules؛ الكود الجديد يذهب إلى الـModule المالك.
- الجداول القديمة تتشارك مؤقتًا `HISDbContext` واحدًا، والـmigrations في `src/Hosts/HIS.Api/Persistence/Migrations`. وحدات Core وSecurity وIdentity وOrganization لها DbContext وschema وmigrations داخل مشروع Infrastructure الخاص بها، والجداول الجديدة تتبع هذا الشكل. القرارات الانتقالية موثقة في [`docs/architecture.md`](docs/architecture.md).
- الـFrontend موجود في مستودع شقيق: `C:\GithupSource\His\HisMedFront` ويعمل بـAngular 19 على المنفذ 4600.
- الـAPI المحلي يعمل على `http://localhost:5236`، والـHTTPS profile على `https://localhost:7294`.
- المعمارية المستهدفة Modular Monolith باستخدام Minimal APIs، لكن التحويل تدريجي. لا تفترض أن Module أو Building Block موجود قبل التحقق من الملفات.

## Mandatory working rules

1. اقرأ الملفات المرتبطة بالـfeature والاختبارات قبل التعديل، وحافظ على التغييرات غير المرتبطة الموجودة في working tree.
2. لا تكسر عقود Angular الحالية أو routes الـAPI أثناء النقل. أضف compatibility endpoint أو نسق التغيير في المستودعين.
3. أي كود جديد داخل المعمارية المستهدفة يتبع: `Domain -> Application -> Infrastructure` مع `Contracts` للعقود العامة.
4. ممنوع أن يعتمد Domain على EF Core أو HTTP أو JWT أو Infrastructure.
5. ممنوع أن تستخدم Module بنية Infrastructure أو DbContext أو جداول Module أخرى مباشرة. استخدم Contracts أو integration service/event.
6. الـMinimal Endpoint رفيع: binding، authorization، إرسال Command/Query، وتحويل النتيجة فقط. لا business logic في endpoint أو `Program.cs`.
7. كل route محمي يصرح بصلاحية واضحة. بيانات `CompanyId`, `FacilityId`, و`BranchId` القادمة من العميل ليست دليل صلاحية.
8. الاستعلامات تطبق scope والصلاحيات داخل SQL قبل count/sort/paging/projection، وتستخدم `AsNoTracking` للقراءة.
9. استخدم `CancellationToken`، DTOs واضحة، Validators، وترتيبًا ثابتًا مع pagination.
10. لا تعرض EF entities من الـAPI ولا تضف Generic CRUD abstraction يخفي قواعد المجال.
11. البيانات الطبية الحساسة لا تسجل في logs، بما في ذلك التشخيص والوصفة ورقم الهوية والتوكن وكلمة المرور.
12. التعديلات الطبية أو المالية متعددة الخطوات تستخدم transaction وحدود فشل واضحة، والحجز يمنع التعارض داخل الباك لا في الواجهة فقط.
13. كل نص ظاهر للمستخدم يدعم العربية والإنجليزية وRTL/LTR. ملفات الواجهة الحالية في `src/app/shared/i18n` داخل مشروع الفرونت.
14. لا تنشئ migration بسبب نقل namespace أو ملفات فقط. افحص SQL الناتج قبل تطبيق migration مادية.
15. لا تعتبر المهمة مكتملة بدون build واختبارات مناسبة، أو توضيح صريح لما تعذر تشغيله.

## Target module ownership

| Module | Owns |
|---|---|
| Identity | المستخدمون، كلمات المرور، الجلسات والتوكنات |
| Security | الصلاحيات والسياسات والتنقل |
| Organization | المنشآت والفروع وإعداداتها والأقسام والتخصصات وفروع المستخدمين |
| ReferenceData | القيم المرجعية والمصطلحات العامة |
| Core | الدول والمدن والعملات وأكواد الضرائب وترقيم المستندات |
| Patients | المريض والعناوين والاتصالات والتأمين والمرفقات |
| Practitioners | الأطباء والممارسون والتراخيص والارتباط بالفروع |
| Scheduling | جداول الأطباء والاستثناءات والفترات والمواعيد |
| Clinical | الزيارات والتشخيصات والوصفات والمصطلحات السريرية |
| Audit | سجل العمليات والأحداث الأمنية |

لا تنقل ملكية كيان بين Modules أو تنشئ نسخة مكررة منه دون قرار معماري موثق.

## Verification

للـBackend:

```powershell
dotnet restore HIS.Solution.sln
dotnet build HIS.Solution.sln --no-restore
dotnet test HIS.Solution.sln --no-build
```

للـFrontend عند تغيير عقد أو شاشة:

```powershell
Set-Location C:\GithupSource\His\HisMedFront
npm run build
```

اقرأ أيضًا:

- [`docs/DEVELOPER-HANDBOOK.md`](docs/DEVELOPER-HANDBOOK.md)
- [`docs/architecture.md`](docs/architecture.md)
- [`docs/module-development-guide.md`](docs/module-development-guide.md)
- [`docs/developer-checklist.md`](docs/developer-checklist.md)

