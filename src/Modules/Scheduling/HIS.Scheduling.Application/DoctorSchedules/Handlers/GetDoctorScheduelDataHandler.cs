using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorSchedules.Queries;
using HIS.Scheduling.Contracts.DoctorSchedules;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Scheduling.Application.DoctorSchedules.Handlers
{
    public sealed class GetDoctorScheduelDataHandler : IRequestHandler<GetDoctorScheduleDataQuery, PagedResult<ScheduleWithNoDetailsDto>>
    {
        private readonly IMapper mapper;
        private readonly IDoctorScheduleMasterRepository doctorScheduleRepo;
        private readonly IQueryBuilderService queryBuilder;

        public GetDoctorScheduelDataHandler(IMapper mapper,IDoctorScheduleMasterRepository doctorScheduleRepo,IQueryBuilderService queryBuilder)
        {
            this.mapper = mapper;
            this.doctorScheduleRepo = doctorScheduleRepo;
            this.queryBuilder = queryBuilder;
        }
        public async Task<PagedResult<ScheduleWithNoDetailsDto>> Handle(GetDoctorScheduleDataQuery request, CancellationToken cancellationToken)
        {
            // Start with base query - all non-deleted doctors with includes
            var query = doctorScheduleRepo.GetQueryable().Include(x => x.Branch)
              .Include(x => x.Status)
              .Include(x => x.Doctor)
                .ThenInclude(x => x.User)
              .Include(x => x.Specialty).Where(x => !x.IsDeleted);
           

            // Apply filters
            query = queryBuilder.ApplyFilters(query, request.QueryRequest.Request.Filters);

            // Apply sorting
            query = queryBuilder.ApplySorting(query, request.QueryRequest.Request.Sort);

            // Apply pagination and get results
            var pagedEntities = await queryBuilder.ApplyPaginationAsync(query, request.QueryRequest.Request.Pagination);

            // Map to DTOs
            var mappedData = mapper.Map<IEnumerable<ScheduleWithNoDetailsDto>>(pagedEntities.Data);
            return new PagedResult<ScheduleWithNoDetailsDto>()
            {
                Data = mappedData,
                TotalRecords = pagedEntities.TotalRecords,
                PageNumber = pagedEntities.PageNumber,
                PageSize = pagedEntities.PageSize,
                TotalPages = pagedEntities.TotalPages,
                HasNextPage = pagedEntities.HasNextPage,
                HasPreviousPage = pagedEntities.HasPreviousPage,
                Metadata = new Dictionary<string, object>
                {
                      { "availableFilters", new List<string> { "DoctorId", "StartTime", "EndTime" } },
                      { "availableSortFields", new List<string> {  "StartTime", "EndTime" } }
                }



            };
        }
    }
}

