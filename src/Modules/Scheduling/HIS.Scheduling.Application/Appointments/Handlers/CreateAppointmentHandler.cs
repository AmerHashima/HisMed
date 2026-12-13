using HIS.Patients.Contracts;
using HIS.Practitioners.Contracts;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.Appointments.Commands;
using HIS.Scheduling.Contracts.Appointments;
using HIS.Scheduling.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Handlers;

public class CreateAppointmentHandler : IRequestHandler<CreateAppointmentCommand, AppointmentDto>
{
    private readonly IAppointmentRepository _repository;
    private readonly IPatientReferenceService _patients;
    private readonly IPractitionerReferenceService _practitioners;
    private readonly IMapper _mapper;

    public CreateAppointmentHandler(
        IAppointmentRepository repository,
        IPatientReferenceService patients,
        IPractitionerReferenceService practitioners,
        IMapper mapper)
    {
        _repository = repository;
        _patients = patients;
        _practitioners = practitioners;
        _mapper = mapper;
    }

    public async Task<AppointmentDto> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        // Validate that the patient exists
        if (!await _patients.ExistsAsync(request.Appointment.PatientId, cancellationToken))
        {
            throw new InvalidOperationException($"Patient with ID '{request.Appointment.PatientId}' not found");
        }

        // Validate that the doctor exists
        if (!await _practitioners.ExistsAsync(request.Appointment.DoctorId, cancellationToken))
        {
            throw new InvalidOperationException($"Doctor with ID '{request.Appointment.DoctorId}' not found");
        }

        // Prevent double-booking the same doctor at the same time
        var sameDay = await _repository.GetAppointmentsByDoctorAsync(request.Appointment.DoctorId, request.Appointment.AppointmentDate, cancellationToken);
        if (sameDay.Any(a => a.AppointmentDate == request.Appointment.AppointmentDate && a.Status != "Cancelled"))
        {
            throw new InvalidOperationException("This time slot is already booked for the selected doctor.");
        }

        var appointment = _mapper.Map<Appointment>(request.Appointment);
        var createdAppointment = await _repository.AddAsync(appointment, cancellationToken);
        
        // Reload with navigation properties
        var appointmentWithDetails = await _repository.GetAppointmentWithDetailsAsync(createdAppointment.Oid, cancellationToken);
        
        return _mapper.Map<AppointmentDto>(appointmentWithDetails);
    }
}
