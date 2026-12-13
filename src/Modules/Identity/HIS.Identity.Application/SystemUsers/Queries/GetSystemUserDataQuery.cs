using HIS.Contracts.Querying;
using HIS.Identity.Contracts.SystemUsers;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Queries;

public record GetSystemUserDataQuery(QueryRequest QueryRequest) : IRequest<PagedResult<SystemUserDto>>;