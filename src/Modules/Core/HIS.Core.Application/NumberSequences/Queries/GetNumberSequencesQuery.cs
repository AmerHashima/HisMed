using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Core.Contracts;
using MediatR;

namespace HIS.Core.Application.NumberSequences.Queries;

public sealed record GetNumberSequencesQuery(PageRequest Page, bool IncludeInactive) : IRequest<PagedResult<NumberSequenceDto>>;
