using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Domain;
using HIS.Infrastructure.Common.Persistence;
namespace HIS.Clinical.Infrastructure.Persistence.Repositories;

public class PrescriptionRepository : BaseRepository<Prescription>, IPrescriptionRepository
{
    public PrescriptionRepository(HISDbContext context) : base(context)
    {
    }
}
