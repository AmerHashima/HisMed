using HIS.Scheduling.Contracts.DoctorSchedules;
using FluentValidation;

namespace HIS.Scheduling.Application.DoctorSchedules.Validators
{
    public  class  DoctorSchdeuleListValidator:AbstractValidator<CreateDetailsDto>
    {
        public DoctorSchdeuleListValidator()
        {

            RuleFor(x => x.SlotDurationMinutes).NotEmpty().WithMessage("SlotDurationMinutes is Required");
            RuleFor(x => x.DayOfWeekId).NotEmpty().WithMessage("DayOfWeekId Cant be null");
            RuleFor(x => x.StartTime).NotEmpty().WithMessage("StartTime is Required")
                .LessThan(x => x.EndTime).WithMessage("StartTime Must be Before EndTime");
            RuleFor(x => x.EndTime).NotEmpty().WithMessage("EndTime is Required");


        }
        
    }
}
