using HIS.Infrastructure.Common.Persistence;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Infrastructure.Persistence.Repositories
{
    public class DoctorScheduelExceptionRepository:BaseRepository<DoctorScheduleException>,IDoctorscheduelExceptionRepository
    {
        private readonly HISDbContext context;

        public DoctorScheduelExceptionRepository(HISDbContext context) : base(context)
        {
            this.context = context;
        }

       public async  Task<IEnumerable<DoctorScheduleException?>> GetSchdeuleExceptionByExceptionDateAsync(DateOnly ExceptionDate,CancellationToken cancellation=default)
        {
           return await context.Set<DoctorScheduleException>().Where(x => x.ExceptionDate == ExceptionDate && !x.IsDeleted ).Include(x => x.Days).ToListAsync(cancellation);   
        }

        public async  Task<IEnumerable<DoctorScheduleException?>> GetSchdeulesExceptionByDoctorIdAsync(Guid DoctorId,CancellationToken cancellation =default)
        {
            return await context.Set<DoctorScheduleException>().Where(x => x.DoctorId == DoctorId && !x.IsDeleted).Include(x => x.Days).ToListAsync(cancellation);
        }

        public async Task<IEnumerable<DoctorScheduleException?>> GetScheduleExceptionByStartTimeAsync(TimeOnly StartTime, CancellationToken cancellation = default)
        {
            return await context.Set<DoctorScheduleException>().Where(x => x.StartTime == StartTime && !x.IsDeleted).Include(x => x.Days).ToListAsync(cancellation); 
        }
        public override async Task<DoctorScheduleException?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
             return await context.Set<DoctorScheduleException>().Where(x => !x.IsDeleted).Include(x => x.Days).FirstOrDefaultAsync(cancellationToken);
        }
        public override async Task<IEnumerable<DoctorScheduleException>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await context.Set<DoctorScheduleException>().Where(x => !x.IsDeleted).Include(x => x.Days).ToListAsync(cancellationToken);
        }
    }
}
