using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.ReferenceData.Application.Abstractions;
using HIS.ReferenceData.Application.AppLookups.Queries;
using HIS.ReferenceData.Contracts.AppLookups;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.ReferenceData.Application.AppLookups.Handlers;

public class GetLookupDataHandler : IRequestHandler<GetLookupDataQuery, PagedResult<AppLookupMasterDto>>
{
    private readonly IAppLookupMasterRepository _repository;
    private readonly IQueryBuilderService _queryBuilder;
    private readonly IMapper _mapper;

    public GetLookupDataHandler(
        IAppLookupMasterRepository repository, 
        IQueryBuilderService queryBuilder,
        IMapper mapper)
    {
        _repository = repository;
        _queryBuilder = queryBuilder;
        _mapper = mapper;
    }

    public async Task<PagedResult<AppLookupMasterDto>> Handle(GetLookupDataQuery request, CancellationToken cancellationToken)
    {
        // Start with base query - all non-deleted lookup masters
        var query = _repository.GetQueryable()
            .Where(x => !x.IsDeleted);

        // Apply filters
        query = _queryBuilder.ApplyFilters(query, request.QueryRequest.Request.Filters);

        // Apply sorting
        query = _queryBuilder.ApplySorting(query, request.QueryRequest.Request.Sort);

        // Apply pagination and get results
        var pagedEntities = await _queryBuilder.ApplyPaginationAsync(
            query.Include(x => x.LookupDetails.Where(d => !d.IsDeleted)),
            request.QueryRequest.Request.Pagination);

        // Map to DTOs
        var mappedData = _mapper.Map<IEnumerable<AppLookupMasterDto>>(pagedEntities.Data);

        // Create paged result with mapped data
        return new PagedResult<AppLookupMasterDto>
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
                { "availableFilters", GetAvailableFilters() },
                { "availableSortFields", GetAvailableSortFields() }
            }
        };
    }

    private static List<string> GetAvailableFilters()
    {
        return new List<string>
        {
            "LookupCode",
            "LookupNameAr", 
            "LookupNameEn",
            "Description",
            "IsSystem",
            "CreatedAt",
            "UpdatedAt"
        };
    }

    private static List<string> GetAvailableSortFields()
    {
        return new List<string>
        {
            "LookupCode",
            "LookupNameAr",
            "LookupNameEn", 
            "IsSystem",
            "CreatedAt",
            "UpdatedAt"
        };
    }
}