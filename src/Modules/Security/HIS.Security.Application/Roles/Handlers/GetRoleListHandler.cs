using HIS.Security.Application.Abstractions;
using HIS.Security.Application.Roles.Queries;
using HIS.Security.Contracts.Roles;
using AutoMapper;
using MediatR;

namespace HIS.Security.Application.Roles.Handlers;

public class GetRoleListHandler : IRequestHandler<GetRoleListQuery, IEnumerable<RoleDto>>
{
    private readonly IRoleRepository _repository;
    private readonly IMapper _mapper;

    public GetRoleListHandler(IRoleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RoleDto>> Handle(GetRoleListQuery request, CancellationToken cancellationToken)
    {
        var roles = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<RoleDto>>(roles);
    }
}