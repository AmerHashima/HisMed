using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.DoctorScheduleExceptions.Queries;
using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Application.DoctorScheduleExceptions.Handlers
{
    public sealed class GetAllDoctorSchedulesExceptionHandler : IRequestHandler<GetAllDoctorsScheduleExceptionQuery, PagedResult<DoctorScheduleExceptionResponseDto>>
    {
        private readonly IMapper mapper;
        private readonly IDoctorscheduelExceptionRepository repository;
        private readonly IQueryBuilderService queryBuilder;

        public GetAllDoctorSchedulesExceptionHandler(IMapper mapper,IDoctorscheduelExceptionRepository repository, IQueryBuilderService queryBuilder)
        {
            this.mapper = mapper;
            this.repository = repository;
            this.queryBuilder= queryBuilder;
        }
        public async Task<PagedResult<DoctorScheduleExceptionResponseDto>> Handle(GetAllDoctorsScheduleExceptionQuery request, CancellationToken cancellationToken)
        {
            // Start with base query - all non-deleted doctors Schedule Exception with includes
            var query = repository.GetQueryable().Include(x => x.Days).Where(x => !x.IsDeleted);


            // Apply filters
            query = queryBuilder.ApplyFilters(query, request.QueryRequest.Request.Filters);

            // Apply sorting
            query = queryBuilder.ApplySorting(query, request.QueryRequest.Request.Sort);

            // Apply pagination and get results
            var pagedEntities = await queryBuilder.ApplyPaginationAsync(query, request.QueryRequest.Request.Pagination);
            

            // Map to DTOs
            var mappedData = mapper.Map<IEnumerable<DoctorScheduleExceptionResponseDto>>(pagedEntities.Data);
            return new PagedResult<DoctorScheduleExceptionResponseDto>()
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
                      { "availableFilters", new List<string> { "DoctorId", "StartTime", "EndTime" , "ExceptionType", "ExceptionDate" } },
                      { "availableSortFields", new List<string> {  "StartTime", "EndTime", "ExceptionType", "ExceptionDate" } }
                }



            };
        }
    }
}
