using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorSchedules.Queries;
using HIS.Scheduling.Contracts.DoctorSchedules;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Application.DoctorSchedules.Handlers
{
    public sealed class GetdoctorScheduleWithoutDetailHandler : IRequestHandler<GetDoctorScheduleWithoutDetailsQuery, IEnumerable<ScheduleWithNoDetailsDto>>
    {
        private readonly IDoctorScheduleMasterRepository repository;
        private readonly IMapper mapper;

        public GetdoctorScheduleWithoutDetailHandler(IDoctorScheduleMasterRepository repository,IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<ScheduleWithNoDetailsDto>> Handle(GetDoctorScheduleWithoutDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = await repository.GetDoctorSchedule();
            return mapper.Map<IEnumerable<ScheduleWithNoDetailsDto>>(result);
        }
    }
}
