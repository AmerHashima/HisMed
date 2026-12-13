using HIS.Security.Application.Abstractions;
using HIS.Security.Application.Roles.Commands;
using HIS.Security.Contracts.Roles;
using HIS.Security.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Security.Application.Roles.Handlers;

public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, RoleDto>
{
    private readonly IRoleRepository _repository;
    private readonly IMapper _mapper;

    public CreateRoleHandler(IRoleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        if (Role.IsAdministratorName(request.Role.Name))
            throw new InvalidOperationException(SecurityErrors.ReservedRoleName);

        // Check if role name already exists
        if (await _repository.RoleNameExistsAsync(request.Role.Name, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Role with name '{request.Role.Name}' already exists");
        }

        var role = _mapper.Map<Role>(request.Role);
        var createdRole = await _repository.AddAsync(role, cancellationToken);

        return _mapper.Map<RoleDto>(createdRole);
    }
}