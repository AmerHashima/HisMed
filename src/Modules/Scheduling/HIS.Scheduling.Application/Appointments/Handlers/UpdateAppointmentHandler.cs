using HIS.Organization.Contracts;
using HIS.Patients.Contracts;
using HIS.Practitioners.Contracts;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.Appointments.Commands;
using HIS.Scheduling.Contracts.Appointments;
using AutoMapper;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Handlers;

public class UpdateAppointmentHandler : IRequestHandler<UpdateAppointmentCommand, AppointmentDto>
{
    private readonly IAppointmentRepository _repository;
    private readonly IPatientReferenceService _patients;
    private readonly IPractitionerReferenceService _practitioners;
    private readonly IBranchAccessService _access;
    private readonly IMapper _mapper;

    public UpdateAppointmentHandler(
        IAppointmentRepository repository,
        IPatientReferenceService patients,
        IPractitionerReferenceService practitioners,
        IBranchAccessService access,
        IMapper mapper)
    {
        _repository = repository;
        _patients = patients;
        _practitioners = practitioners;
        _access = access;
        _mapper = mapper;
    }

    public async Task<AppointmentDto> Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _repository.GetByIdAsync(request.Appointment.Oid, cancellationToken);
        if (appointment == null)
        {
            throw new InvalidOperationException($"Appointment with ID '{request.Appointment.Oid}' not found");
        }

        await _access.EnsureCanWriteAsync(cancellationToken, appointment.BranchId, request.Appointment.BranchId);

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

        // Update properties
        appointment.PatientId = request.Appointment.PatientId;
        appointment.DoctorId = request.Appointment.DoctorId;
        appointment.AppointmentDate = request.Appointment.AppointmentDate;
        appointment.AppointmentType = request.Appointment.AppointmentType;
        appointment.Status = request.Appointment.Status;
        appointment.Reason = request.Appointment.Reason;
        appointment.BranchId = request.Appointment.BranchId;

        await _repository.UpdateAsync(appointment, cancellationToken);

        // Reload with navigation properties
        var appointmentWithDetails = await _repository.GetAppointmentWithDetailsAsync(appointment.Oid, cancellationToken);

        return _mapper.Map<AppointmentDto>(appointmentWithDetails);
    }
}
