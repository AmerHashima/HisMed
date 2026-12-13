# HisMed developer checklist

استخدم هذه القائمة مع كل Pull Request أو تسليم.

## التصميم

- [ ] التغيير داخل Module المالك الصحيح.
- [ ] لم يتم تكرار entity مملوكة لوحدة أخرى.
- [ ] Domain لا يعتمد على EF أو HTTP أو cache أو خدمات خارجية.
- [ ] الاعتماد بين Modules يمر عبر Contracts فقط.
- [ ] تم الحفاظ على توافق الكود القديم أثناء مرحلة النقل.

## API وApplication

- [ ] Endpoint رفيع ويرسل Command/Query.
- [ ] يوجد Validator وقواعد الفلاتر والفرز واضحة.
- [ ] list DTO منفصل عن detail DTO.
- [ ] الأخطاء المتوقعة تستخدم Result/Error المناسب.
- [ ] `CancellationToken` يصل إلى عمليات I/O.
- [ ] عقد Angular متوافق أو تم تحديثه واختباره.

## الأمان والخصوصية

- [ ] كل route له permission مناسبة.
- [ ] scope المنشأة والفرع مفروض من مصدر موثوق.
- [ ] list/detail/update/delete/export تطبق عزلًا متكافئًا.
- [ ] لا PHI/PII أو secrets أو tokens في logs أو diff.
- [ ] الوصول للبيانات الطبية الحساسة مدقق بالـAudit عند الحاجة.

## قاعدة البيانات

- [ ] القراءة تستخدم `AsNoTracking` وprojection.
- [ ] الفلترة والترتيب والترقيم داخل SQL.
- [ ] لا N+1 أو `Include` واسع للقوائم.
- [ ] transaction وconstraints تغطي العمليات متعددة الخطوات.
- [ ] التعارض والتزامن محميان في الباك/قاعدة البيانات.
- [ ] migration تخص Module واحدًا وSQL الناتج تمت مراجعته.
- [ ] لا migration لتغيير ملفات أو namespaces فقط.

## الترجمة والواجهة

- [ ] النصوص العربية والإنجليزية مضافة.
- [ ] RTL وLTR يعملان.
- [ ] loading/empty/error/validation حالات واضحة.
- [ ] التاريخ والمنطقة الزمنية يعرضان بصورة صحيحة.

## التحقق

```powershell
dotnet restore HIS.Solution.sln
dotnet build HIS.Solution.sln --no-restore
dotnet test HIS.Solution.sln --no-build
```

- [ ] Build بلا أخطاء جديدة.
- [ ] Unit tests تغطي قواعد المجال الجديدة.
- [ ] Integration tests تغطي route والصلاحيات والعزل.
- [ ] Architecture tests تمر عند إضافة/تغيير Module.
- [ ] `npm run build` يمر إذا تغير عقد أو كود الواجهة.
- [ ] التوثيق وSYSTEM_DESCRIPTION_AR محدثان إذا تغير السلوك العام.
- [ ] تم توضيح أي اختبار أو deployment لم يتم تشغيله.

