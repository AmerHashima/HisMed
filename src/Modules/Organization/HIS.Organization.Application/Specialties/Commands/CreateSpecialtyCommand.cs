using HIS.Organization.Contracts.Specialties;
using MediatR;

namespace HIS.Organization.Application.Specialties.Commands;

public record CreateSpecialtyCommand(CreateSpecialtyDto Specialty) : IRequest<SpecialtyDto>;