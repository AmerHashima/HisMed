using HIS.Practitioners.Contracts.Doctors;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Commands;

public record CreateDoctorCommand(CreateDoctorDto Doctor) : IRequest<DoctorDto>;