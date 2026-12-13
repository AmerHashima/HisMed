using MediatR;

namespace HIS.Organization.Application.Specialties.Commands;

public record DeleteSpecialtyCommand(Guid Id) : IRequest<bool>;