namespace HIS.Core.Contracts;

/// <summary>Documents that get a number from a counter.</summary>
public static class DocumentTypes
{
    public const string PatientFile = "PATIENT_FILE";
    public const string Visit = "VISIT";
    public const string Admission = "ADMISSION";
    public const string Invoice = "INVOICE";
    public const string CreditNote = "CREDIT_NOTE";
    public const string Receipt = "RECEIPT";
    public const string Refund = "REFUND";

    public static readonly IReadOnlyCollection<string> All =
        [PatientFile, Visit, Admission, Invoice, CreditNote, Receipt, Refund];
}

public interface INumberSequenceService
{
    /// <summary>
    /// Takes the next number, for the branch if it has its own counter and from the general one otherwise.
    /// The number is taken for good at once: if the caller fails later, it is skipped and never reused.
    /// </summary>
    Task<string> NextAsync(string documentType, Guid? branchId, CancellationToken cancellationToken = default);
}
