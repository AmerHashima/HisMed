using HIS.Organization.Contracts.Specialties;
using MediatR;

namespace HIS.Organization.Application.Specialties.Queries;

public record GetSpecialtyByIdQuery(Guid Id) : IRequest<SpecialtyDto?>;