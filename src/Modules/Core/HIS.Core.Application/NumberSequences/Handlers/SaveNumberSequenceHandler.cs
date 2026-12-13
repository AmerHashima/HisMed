using HIS.Core.Application.NumberSequences.Commands;
using HIS.Core.Contracts;
using HIS.Core.Domain;
using HIS.Organization.Contracts;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.NumberSequences.Handlers;

internal sealed class SaveNumberSequenceHandler(ICoreDbContext db, IBranchReferenceService branches)
    : IRequestHandler<SaveNumberSequenceCommand, Result<NumberSequenceDto>>
{
    public async Task<Result<NumberSequenceDto>> Handle(SaveNumberSequenceCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        NumberSequence? entity;
        if (command.Id is { } id)
        {
            entity = await db.NumberSequences.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (entity is null)
                return Result<NumberSequenceDto>.Failure(CoreErrors.NotFound);
            if (entity.DocumentType != request.DocumentType || entity.BranchId != request.BranchId)
                return Result<NumberSequenceDto>.Failure(CoreErrors.SequenceIsFixed);
            if (request.NextNumber < entity.NextNumber)
                return Result<NumberSequenceDto>.Failure(CoreErrors.SequenceCannotGoBack);
            entity.Update(request.Prefix, request.NextNumber, request.Padding, request.IsActive);
        }
        else
        {
            if (request.BranchId is { } branchId && !await branches.ExistsAsync(branchId, cancellationToken))
                return Result<NumberSequenceDto>.Failure(CoreErrors.BranchNotFound);
            if (await db.NumberSequences.AnyAsync(
                item => item.DocumentType == request.DocumentType && item.BranchId == request.BranchId, cancellationToken))
                return Result<NumberSequenceDto>.Failure(CoreErrors.SequenceExists);
            entity = new NumberSequence(
                request.DocumentType, request.BranchId, request.Prefix, request.NextNumber, request.Padding, request.IsActive);
            db.NumberSequences.Add(entity);
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // A document took a number while the screen was open; saving now would move the counter back.
            return Result<NumberSequenceDto>.Failure(CoreErrors.SequenceCannotGoBack);
        }

        return Result<NumberSequenceDto>.Success(new(
            entity.Id, entity.DocumentType, entity.BranchId, entity.Prefix, entity.NextNumber, entity.Padding,
            NumberSequence.Format(entity.Prefix, entity.NextNumber, entity.Padding), entity.IsActive));
    }
}
