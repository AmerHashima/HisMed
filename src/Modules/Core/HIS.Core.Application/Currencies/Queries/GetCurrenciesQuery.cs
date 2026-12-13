using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Core.Contracts;
using MediatR;

namespace HIS.Core.Application.Currencies.Queries;

public sealed record GetCurrenciesQuery(PageRequest Page, bool IncludeInactive) : IRequest<PagedResult<CurrencyDto>>;
