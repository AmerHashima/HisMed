using HIS.SharedKernel;

namespace HIS.Core.Application;

internal static class CoreErrors
{
    public static Error NotFound => new("Core.NotFound",
        LocalizedText.Pick("The record was not found", "السجل غير موجود"), ErrorType.NotFound);

    public static Error CodeInUse => new("Core.CodeInUse",
        LocalizedText.Pick("This code is already in use", "الكود مستخدم بالفعل"), ErrorType.Conflict);

    public static Error CountryNotFound => new("Core.Country.NotFound",
        LocalizedText.Pick("The country was not found", "الدولة غير موجودة"), ErrorType.Validation);

    public static Error BranchNotFound => new("Core.Branch.NotFound",
        LocalizedText.Pick("The branch was not found", "الفرع غير موجود"), ErrorType.Validation);

    public static Error SequenceExists => new("Core.NumberSequence.Exists",
        LocalizedText.Pick("This document already has a counter for the branch", "المستند له تسلسل بالفعل في هذا الفرع"),
        ErrorType.Conflict);

    public static Error SequenceIsFixed => new("Core.NumberSequence.Fixed",
        LocalizedText.Pick("The document type and branch of a counter cannot change", "لا يمكن تغيير نوع المستند أو الفرع لتسلسل موجود"),
        ErrorType.Conflict);

    public static Error SequenceCannotGoBack => new("Core.NumberSequence.CannotGoBack",
        LocalizedText.Pick(
            "The next number cannot be lower than the current one. Reload and try again.",
            "الرقم التالي لا يقل عن الرقم الحالي. حدّث الصفحة وحاول مرة أخرى."),
        ErrorType.Conflict);
}
