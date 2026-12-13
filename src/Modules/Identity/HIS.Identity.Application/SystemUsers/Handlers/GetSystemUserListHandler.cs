using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.SystemUsers.Queries;
using HIS.Identity.Contracts.SystemUsers;
using HIS.Identity.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Handlers;

public class GetSystemUserListHandler : IRequestHandler<GetSystemUserListQuery, IEnumerable<SystemUserDto>>
{
    private readonly ISystemUserRepository _repository;
    private readonly IMapper _mapper;

    public GetSystemUserListHandler(ISystemUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SystemUserDto>> Handle(GetSystemUserListQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<SystemUser> users;

      if (!request.IncludeInactive)
        {
            users = await _repository.GetActiveUsersAsync(cancellationToken);
        }
        else
        {
            users = await _repository.GetAllAsync(cancellationToken);
        }

        return _mapper.Map<IEnumerable<SystemUserDto>>(users);
    }
}