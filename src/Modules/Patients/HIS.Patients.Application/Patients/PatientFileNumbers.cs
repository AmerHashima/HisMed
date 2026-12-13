using HIS.Core.Contracts;
using HIS.Patients.Application.Abstractions;

namespace HIS.Patients.Application.Patients;

internal static class PatientFileNumbers
{
    /// <summary>Skips numbers already on file, which happens when two branch counters share a prefix.</summary>
    public static async Task<string> NextFileNumberAsync(
        this INumberSequenceService sequences, IPatientRepository patients, Guid branchId, CancellationToken cancellationToken)
    {
        string number;
        do
        {
            number = await sequences.NextAsync(DocumentTypes.PatientFile, branchId, cancellationToken);
        }
        while (await patients.MRNExistsAsync(number, cancellationToken));

        return number;
    }
}
