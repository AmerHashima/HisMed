using HIS.Practitioners.Contracts.Doctors;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Commands;

public record UpdateDoctorCommand(UpdateDoctorDto Doctor) : IRequest<DoctorDto>;