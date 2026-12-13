using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorScheduleExceptions.Commands;
using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Application.DoctorScheduleExceptions.Handlers
{
    public sealed class UpdateDoctorScheduleExceptionHandler : IRequestHandler<UpdateDoctorScheduleCommand, DoctorScheduleExceptionResponseDto>
    {
        private readonly IMapper mapper;
        private readonly IDoctorscheduelExceptionRepository repository;

        public UpdateDoctorScheduleExceptionHandler(IMapper mapper, IDoctorscheduelExceptionRepository repository) 
        {
            this.mapper = mapper;
            this.repository = repository;
        }
        public async Task<DoctorScheduleExceptionResponseDto> Handle(UpdateDoctorScheduleCommand request, CancellationToken cancellationToken)
        {
            var ExsistingScheduelException = await repository.GetByIdAsync(request.DoctorScheduleException.Oid,cancellationToken);
            if(ExsistingScheduelException ==null)
                throw new KeyNotFoundException($"DoctorScheduleException with ID {request.DoctorScheduleException.Oid} not found");
            mapper.Map(request.DoctorScheduleException, ExsistingScheduelException);
            await repository.UpdateAsync(ExsistingScheduelException,cancellationToken);
            return mapper.Map<DoctorScheduleExceptionResponseDto>(ExsistingScheduelException);
        }
    }
}
