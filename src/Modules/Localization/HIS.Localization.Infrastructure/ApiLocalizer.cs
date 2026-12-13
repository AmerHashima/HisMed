using System.Globalization;
using HIS.Contracts.Localization;

namespace HIS.Localization.Infrastructure;

public sealed class ApiLocalizer : IApiLocalizer
{
    private static readonly IReadOnlyDictionary<string, (string En, string Ar)> Messages =
        new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["OperationCompleted"] = ("Operation completed successfully", "تمت العملية بنجاح"),
            ["ResourceCreated"] = ("Resource created successfully", "تم إنشاء السجل بنجاح"),
            ["ResourceDeleted"] = ("Resource deleted successfully", "تم حذف السجل بنجاح"),
            ["ValidationFailed"] = ("Validation failed", "فشل التحقق من البيانات"),
            ["Unauthorized"] = ("You are not authorized to access this resource", "غير مصرح لك بالوصول إلى هذا المورد"),
            ["UnauthorizedAccess"] = ("Unauthorized access", "وصول غير مصرح به"),
            ["Forbidden"] = ("You do not have permission to perform this action", "ليس لديك صلاحية لتنفيذ هذا الإجراء"),
            ["NotFound"] = ("The requested resource was not found", "المورد المطلوب غير موجود"),
            ["InternalServerError"] = ("An internal server error occurred", "حدث خطأ داخلي في الخادم"),
            ["RequestProcessingError"] = ("An error occurred while processing your request", "حدث خطأ أثناء معالجة طلبك"),
            ["UnsupportedLanguage"] = ("Unsupported language. Supported languages are Arabic and English.", "اللغة غير مدعومة. اللغات المتاحة هي العربية والإنجليزية.")
        };

    public string this[string key] => Messages.TryGetValue(key, out var value)
        ? (Language == "ar" ? value.Ar : value.En)
        : key;

    public string Language => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "ar" : "en";
    public string Direction => Language == "ar" ? "rtl" : "ltr";
}
