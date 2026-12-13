using HIS.Organization.Contracts.Specialties;
using MediatR;

namespace HIS.Organization.Application.Specialties.Queries;

public record GetSpecialtyListQuery(bool ActiveOnly = true) : IRequest<IEnumerable<SpecialtyDto>>;