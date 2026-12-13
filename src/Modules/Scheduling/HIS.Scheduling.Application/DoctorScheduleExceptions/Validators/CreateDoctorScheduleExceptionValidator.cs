using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Application.DoctorScheduleExceptions.Validators
{
    public sealed class CreateDoctorScheduleExceptionValidator:AbstractValidator<CreateDoctorScheduleExceptionDto>
    {
        public CreateDoctorScheduleExceptionValidator()
        {
            RuleFor(x => x.ExceptionDate).NotEmpty().WithMessage("ExceptionDate is Required");
            RuleFor(x => x.ExceptionType).NotEmpty().WithMessage("ExceptionType is Required");
            RuleFor(x => x.StartTime).NotEmpty().WithMessage("StartTime is Required")
                .LessThan(x => x.EndTime).WithMessage("StartTime Must be Before EndTime");
            RuleFor(x => x.EndTime).NotEmpty().WithMessage(" EndTime is Required");
            
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage(" DoctorId is Required");
            RuleFor(x => x.DayOfWeekId).NotEmpty().WithMessage(" DayOfWeekId is Required");

        }
    }
}
