using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorSchedules.Queries;
using HIS.Scheduling.Contracts.DoctorSchedules;
using AutoMapper;
using MediatR;

namespace HIS.Scheduling.Application.DoctorSchedules.Handlers
{
    public sealed class GetDoctorScheduleListHandler : IRequestHandler<GetDoctorSchdeuleListQuery, IEnumerable<CreateSingleScheduleResponse>>
    {
        private readonly IMapper mapper;
        private readonly IDoctorScheduleMasterRepository repository;

        public GetDoctorScheduleListHandler(IMapper mapper,IDoctorScheduleMasterRepository repository)
        {
            this.mapper = mapper;
            this.repository = repository;
        }
        public async Task<IEnumerable<CreateSingleScheduleResponse>> Handle(GetDoctorSchdeuleListQuery request, CancellationToken cancellationToken)
        {
         
                var schedules = await repository.GetAllAsync(cancellationToken);
            
            return mapper.Map<IEnumerable<CreateSingleScheduleResponse>>(schedules);

        }
    }
}
