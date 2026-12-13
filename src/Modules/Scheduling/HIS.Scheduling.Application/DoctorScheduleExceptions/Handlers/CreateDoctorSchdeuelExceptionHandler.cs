using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorScheduleExceptions.Commands;
using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using HIS.Scheduling.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Scheduling.Application.DoctorScheduleExceptions.Handlers
{
    public sealed class CreateDoctorSchdeuelExceptionHandler : IRequestHandler<CreateDoctorScheduelExceptionCommand, DoctorScheduleExceptionResponseDto>
    {
        private readonly IMapper mapper;
        private readonly IDoctorscheduelExceptionRepository repository;

        public CreateDoctorSchdeuelExceptionHandler(IMapper mapper,IDoctorscheduelExceptionRepository repository)
        {
            this.mapper = mapper;
            this.repository = repository;
        }
        public async Task<DoctorScheduleExceptionResponseDto> Handle(CreateDoctorScheduelExceptionCommand request, CancellationToken cancellationToken)
        {
            var DoctorException = mapper.Map<DoctorScheduleException>(request.DoctorScheduelException);
            var exception = await repository.AddAsync(DoctorException);
            var result = await repository.GetByIdAsync(exception.Oid); 
            return mapper.Map<DoctorScheduleExceptionResponseDto>(result);
        }
    }
}
