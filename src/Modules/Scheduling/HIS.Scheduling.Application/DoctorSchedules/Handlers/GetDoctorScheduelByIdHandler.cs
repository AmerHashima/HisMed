using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorSchedules.Queries;
using HIS.Scheduling.Contracts.DoctorSchedules;
using MediatR;
using AutoMapper;

namespace HIS.Scheduling.Application.DoctorSchedules.Handlers
{
    public sealed class GetDoctorScheduelByIdHandler : IRequestHandler<GetDoctorSchedualByIdQuery, CreateSingleScheduleResponse?>
    {
        private readonly IMapper mapper;
        private readonly IDoctorScheduleMasterRepository repository;

        public GetDoctorScheduelByIdHandler(IMapper mapper,IDoctorScheduleMasterRepository repository)
        {
            this.mapper = mapper;
            this.repository = repository;
        }
        public async  Task<CreateSingleScheduleResponse?> Handle(GetDoctorSchedualByIdQuery request, CancellationToken cancellationToken)
        {
            var Schdeuel = await repository.GetByIdAsync(request.Id,cancellationToken);

            return Schdeuel == null ? null : mapper.Map<CreateSingleScheduleResponse>(Schdeuel);
        }
    }
}
