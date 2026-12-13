using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorScheduleExceptions.Queries;
using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using AutoMapper;
using MediatR;
namespace HIS.Scheduling.Application.DoctorScheduleExceptions.Handlers
{
    public sealed class GetDoctorScheduelExceptionByIdHandler : IRequestHandler<GetDoctorScheduelExceptionByIdQuery, DoctorScheduleExceptionResponseDto?>
    {
        private readonly IMapper mapper;
        private readonly IDoctorscheduelExceptionRepository repository;

        public GetDoctorScheduelExceptionByIdHandler(IMapper mapper, IDoctorscheduelExceptionRepository repository)
        {
            this.mapper = mapper;
            this.repository = repository;
        }
        public async Task<DoctorScheduleExceptionResponseDto?> Handle(GetDoctorScheduelExceptionByIdQuery request, CancellationToken cancellationToken)
        {
            var Schdeuel = await repository.GetByIdAsync(request.id);

            return Schdeuel == null ? null : mapper.Map<DoctorScheduleExceptionResponseDto>(Schdeuel);
        }
    }
}
