using HIS.Organization.Contracts.Specialties;
using MediatR;

namespace HIS.Organization.Application.Specialties.Commands;

public record UpdateSpecialtyCommand(UpdateSpecialtyDto Specialty) : IRequest<SpecialtyDto>;