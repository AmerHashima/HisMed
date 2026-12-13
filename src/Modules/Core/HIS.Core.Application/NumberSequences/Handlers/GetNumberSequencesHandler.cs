using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Core.Application.NumberSequences.Queries;
using HIS.Core.Contracts;
using HIS.Core.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.NumberSequences.Handlers;

internal sealed class GetNumberSequencesHandler(ICoreDbContext db)
    : IRequestHandler<GetNumberSequencesQuery, PagedResult<NumberSequenceDto>>
{
    public Task<PagedResult<NumberSequenceDto>> Handle(GetNumberSequencesQuery query, CancellationToken cancellationToken)
    {
        var search = query.Page.Search?.Trim();
        return db.NumberSequences.AsNoTracking()
            .Where(item => query.IncludeInactive || item.IsActive)
            .Where(item => string.IsNullOrEmpty(search) ||
                item.DocumentType.Contains(search) || item.Prefix.Contains(search))
            .OrderBy(item => item.DocumentType).ThenBy(item => item.BranchId)
            .Select(item => new NumberSequenceDto(
                item.Id, item.DocumentType, item.BranchId, item.Prefix, item.NextNumber, item.Padding,
                NumberSequence.Format(item.Prefix, item.NextNumber, item.Padding), item.IsActive))
            .ToPagedResultAsync(query.Page, cancellationToken);
    }
}
