using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorSchedules.Commands;
using HIS.Scheduling.Contracts.DoctorSchedules;
using HIS.Scheduling.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Scheduling.Application.DoctorSchedules.Handlers
{
    public sealed class DoctorScheduleHandler : IRequestHandler<CreateDoctorScheduleCommand, CreateSingleScheduleResponse>
    {
        private readonly IDoctorScheduleMasterRepository _masterRepo;
        private readonly IMapper _mapper;
        private readonly IDoctorScheduleValidationService service;

        public DoctorScheduleHandler(IDoctorScheduleMasterRepository masterRepo, IMapper mapper,IDoctorScheduleValidationService service)
        {
            _masterRepo = masterRepo;
            _mapper = mapper;
            this.service = service;
        }

        public async Task<CreateSingleScheduleResponse> Handle(CreateDoctorScheduleCommand request, CancellationToken cancellationToken)
        {
            var master = _mapper.Map<DoctorScheduleMaster>(request.DoctorSechedule);
            if (await service.HasOverLap(master.BranchId, master.SpecialtyId, master.DoctorId,master.StartDate,master.EndDate, master.Details, cancellation: cancellationToken))
            {
               throw  new InvalidOperationException($"A doctor with Specialty: {master.SpecialtyId} and Branch: {master.BranchId} " +
                    "already has an overlapping time slot on the same day.");
            }

            var created = await _masterRepo.AddAsync(master);
            var result = await _masterRepo.GetByIdAsync(created.Oid, cancellationToken);

            return _mapper.Map<CreateSingleScheduleResponse>(result);
        }
    }
}
