using HIS.Application.Common.Querying;
using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Icd110.Queries;
using HIS.Clinical.Contracts.Icd110;
using HIS.Contracts.Querying;
using AutoMapper;
using MediatR;

namespace HIS.Clinical.Application.Icd110.Handlers
{
    public sealed class GetEmrIcd110DataHandler : IRequestHandler<GetEmrIcd110DataQuery, PagedResult<EmrResponseDto>>
    {
        private readonly IQueryBuilderService queryBuilder;
        private readonly IMapper mapper;
        private readonly IEmrRepository repository;

        public GetEmrIcd110DataHandler(IQueryBuilderService queryBuilder, IMapper mapper, IEmrRepository repository)
        {
            this.queryBuilder = queryBuilder;
            this.mapper = mapper;
            this.repository = repository;
        }
        public async Task<PagedResult<EmrResponseDto>> Handle(GetEmrIcd110DataQuery request, CancellationToken cancellationToken)
        {
            // Start with base query - all non-deleted doctors with includes
            var query = repository.GetQueryable().Where(x => !x.IsDeleted);


            // Apply filters
            query = queryBuilder.ApplyFilters(query, request.QueryRequest.Request.Filters);

            // Apply sorting
            query = queryBuilder.ApplySorting(query, request.QueryRequest.Request.Sort);

            // Apply pagination and get results
            var pagedEntities = await queryBuilder.ApplyPaginationAsync(query, request.QueryRequest.Request.Pagination);

            // Map to DTOs
            var mappedData = mapper.Map<IEnumerable<EmrResponseDto>>(pagedEntities.Data);
            return new PagedResult<EmrResponseDto>()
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
                    { "availableFilters", new List<string> { "Level" } },
                    { "availableSortFields", new List<string> { "CodeId", "AustCode" } }
                }
            };
        }
    }
}
