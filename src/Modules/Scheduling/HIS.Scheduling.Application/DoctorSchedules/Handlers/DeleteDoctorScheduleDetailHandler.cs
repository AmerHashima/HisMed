using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorSchedules.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Application.DoctorSchedules.Handlers
{
    public sealed class DeleteDoctorScheduleDetailHandler : IRequestHandler<DeleteDoctorScheduleDetailCommand,bool>
    {
        private readonly IDoctorScheduleMasterRepository _repository;

        public DeleteDoctorScheduleDetailHandler(IDoctorScheduleMasterRepository repository)
        {
            _repository = repository;
        }
        public async Task<bool> Handle(DeleteDoctorScheduleDetailCommand request, CancellationToken cancellationToken)
        {
            var details = await _repository.GetSchedulDetailsById(request.Id,cancellationToken);
            if (details == null)
            {
                return false;
            }
            await _repository.DeleteScheduleDetailsById(details.Oid, cancellationToken);
            return true;
        }
    }
}
