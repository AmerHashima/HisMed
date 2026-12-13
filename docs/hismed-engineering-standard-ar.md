# معيار HisMed الإلزامي للتطوير والمراجعة

هذا المستند مرجع إلزامي للكود الجديد، ونقطة الهدف أثناء تحويل الكود القديم. نجاح الشاشة أو endpoint وظيفيًا لا يكفي إذا خالف الأمان أو ملكية البيانات أو قواعد المجال.

## 1. المعمارية والملكية

- النظام Modular Monolith مستهدف، والتحويل تدريجي من المعمارية الحالية.
- كل Module يملك Domain وApplication وContracts وInfrastructure وDbContext وmigrations الخاصة به.
- التواصل المباشر بين Modules يتم عبر Contracts فقط.
- يمنع الوصول إلى Infrastructure أو DbContext أو جداول Module آخر.
- Domain يحتوي invariants وstate transitions وevents فقط.
- لا business logic في `Program.cs` أو Endpoint أو Angular component.
- لا تنشأ Shared entity لأنها مستخدمة في مكانين؛ يجب تحديد مالك واحد وعقد تكامل.

## 2. حالات الاستخدام والـAPI

- كل عملية واضحة لها Command/Query وHandler وValidator مستقل عند الحاجة.
- Minimal Endpoint مسؤول عن HTTP binding وauthorization وdispatch وتحويل النتيجة فقط.
- list/search يعيد List DTO خفيفًا، وget-by-id يعيد Detail DTO.
- البحث المتقدم يستخدم envelope موحدًا وallowlist للفلاتر والفرز.
- لا يسمح بـ`GetAll` غير محدود. Dropdown يستخدم endpoint صغيرًا وبحثًا server-side.
- التغييرات الكاسرة تستخدم versioning أو compatibility layer حتى تحديث Angular.
- جميع العمليات غير المتزامنة تمرر `CancellationToken`.
- أخطاء المجال المتوقعة لا تتحول إلى 500؛ تستخدم Result/Error موحدًا.

## 3. الأمان والخصوصية الطبية

- كل route محمي بصلاحية محددة مثل `Patients.View` أو `Appointments.Cancel`.
- scope المنشأة والفرع يأتي من هوية موثوقة، وليس من header أو body فقط.
- يطبق scope على list/detail/update/delete/export وباقي actions بنفس المستوى.
- Deny صريح يسبق Allow عند دعم overrides.
- لا تسجل PHI/PII أو كلمات المرور أو التوكنات في logs.
- لا تعاد بيانات سريرية أو تأمينية أكثر مما تحتاجه الشاشة.
- أي export لبيانات المرضى يحتاج permission وaudit وحد حجم وسياسة وصول.
- الملفات المرفوعة تتحقق من النوع والحجم والاسم والتخزين الآمن، ولا يثق في MIME القادم من العميل وحده.

## 4. البيانات والأداء

- القراءة تستخدم `AsNoTracking` وprojection مباشر إلى DTO.
- filter/scope/count/sort/paging تنفذ في SQL.
- يمنع `ToList` قبل الفلترة والترقيم وN+1 و`Include` العام للقوائم.
- يستخدم ترتيب ثابت للصفحات، وفهارس للأعمدة المستخدمة فعليًا.
- قواعد uniqueness والتعارض المهمة تحرس بقيود قاعدة البيانات أو transaction مناسبة.
- منع double booking للطبيب/الغرفة/الجهاز مسؤولية الباك وقاعدة البيانات، لا فحص الواجهة فقط.
- تستخدم UTC للتخزين، ويحدد timezone المنشأة عند العرض والحسابات التشغيلية.
- التغييرات المتزامنة الحساسة تستخدم concurrency token عندما يكون فقد التعديل غير مقبول.
- Audit fields تملأ من المستخدم الحالي بعد نجاح العملية.

## 5. التكامل والأحداث

- اسم Integration Event بصيغة حدث وقع بالفعل، مثل `AppointmentBooked`.
- الحدث لا يعرض entity داخلية؛ يستخدم عقدًا ثابتًا ومعرفات ووقت حدوث.
- العمليات التي تتطلب atomic persistence/event تستخدم Outbox بعد توفر التنفيذ الإنتاجي.
- المستهلك idempotent ويستخدم Inbox أو مفتاح عملية لمنع التكرار.
- استدعاء ERP له timeout وcancellation وretry محدود فقط للعمليات الآمنة.
- فشل ERP لا يترك Encounter أو صرف دواء في حالة غامضة؛ توثق حالة العملية وإمكانية إعادة المحاولة.

## 6. الترجمة والواجهة

- كل النصوص الجديدة لها `ar` و`en` ولا تكتب ترجمة داخل component بشكل متفرق.
- تدعم الشاشة RTL/LTR، والتواريخ الميلادية والمنطقة الزمنية والأرقام وفق معيار النظام.
- تعرض الواجهة الاسم حسب اللغة مع fallback للقيمة المتاحة.
- لا تحسب Angular إجماليات طبية/مالية أو صلاحية موعد بدل الباك.
- loading وempty وvalidation وAPI error حالات إلزامية لكل شاشة بيانات.
- تغيير عقد API يستلزم مراجعة service/store/model والشاشة في `HisMedFront`.

## 7. الاختبارات

- Domain tests للقواعد والانتقالات.
- Handler tests لحالات الاستخدام والرفض المتوقع.
- Integration tests للـEndpoint وقاعدة البيانات والصلاحية والعزل.
- Architecture tests لمنع مراجع Module غير المسموحة.
- اختبارات تعارض المواعيد والتزامن والمنطقة الزمنية.
- اختبارات العربية والإنجليزية عند تغيير UI أو عقود الأسماء.
- لا تستعمل بيانات مرضى حقيقية في الاختبارات أو fixtures.

## 8. Definition of Done

- الكود في Module المالك الصحيح.
- لا توجد dependency غير مسموحة.
- routes والصلاحيات والعزل مطبقة.
- migration تمت مراجعتها ولم تحذف أو تنقل بيانات بلا خطة.
- API compatibility محفوظة أو موثقة ومحدثة في الفرونت.
- build والاختبارات المناسبة نجحت.
- الترجمة والتوثيق محدثان.
- لا أسرار ولا PHI/PII في diff أو logs أو test artifacts.
- ما لم يتم اختباره أو نشره مذكور صراحة في التسليم.

