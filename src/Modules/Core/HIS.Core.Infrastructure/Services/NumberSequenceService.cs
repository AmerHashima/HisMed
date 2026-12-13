using HIS.Core.Contracts;
using HIS.Core.Domain;
using HIS.Core.Infrastructure.Persistence;
using HIS.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Infrastructure.Services;

internal sealed class NumberSequenceService(CoreDbContext db) : INumberSequenceService
{
    public async Task<string> NextAsync(string documentType, Guid? branchId, CancellationToken cancellationToken = default)
    {
        var issued = (branchId is null ? null : await TakeAsync(documentType, branchId, cancellationToken))
            ?? await TakeAsync(documentType, null, cancellationToken)
            ?? throw new InvalidOperationException(LocalizedText.Pick(
                $"No active number sequence is set up for {documentType}.",
                $"لا يوجد تسلسل أرقام مفعّل للمستند {documentType}."));

        return NumberSequence.Format(issued.Prefix, issued.Number, issued.Padding);
    }

    /// <summary>One statement reads and moves the counter, so two requests can never get the same number.</summary>
    private async Task<IssuedNumber?> TakeAsync(string documentType, Guid? branchId, CancellationToken cancellationToken)
    {
        var rows = await db.Database.SqlQuery<IssuedNumber>(
            $"""
            UPDATE [core].[NumberSequences]
            SET [NextNumber] = [NextNumber] + 1
            OUTPUT deleted.[Prefix], deleted.[NextNumber] AS [Number], deleted.[Padding]
            WHERE [DocumentType] = {documentType}
              AND [IsActive] = 1
              AND ([BranchId] = {branchId} OR ([BranchId] IS NULL AND {branchId} IS NULL))
            """).ToListAsync(cancellationToken);
        return rows.SingleOrDefault();
    }

    private sealed record IssuedNumber(string Prefix, long Number, byte Padding);
}
