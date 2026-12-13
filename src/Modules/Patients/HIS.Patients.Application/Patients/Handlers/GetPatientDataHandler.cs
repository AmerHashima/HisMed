using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Patients.Queries;
using HIS.Patients.Contracts.Patients;
using AutoMapper;
using MediatR;

namespace HIS.Patients.Application.Patients.Handlers;

public class GetPatientDataHandler : IRequestHandler<GetPatientDataQuery, PagedResult<PatientDto>>
{
    private readonly IPatientRepository _repository;
    private readonly IQueryBuilderService _queryBuilder;
    private readonly IMapper _mapper;

    public GetPatientDataHandler(
        IPatientRepository repository, 
        IQueryBuilderService queryBuilder,
        IMapper mapper)
    {
        _repository = repository;
        _queryBuilder = queryBuilder;
        _mapper = mapper;
    }

    public async Task<PagedResult<PatientDto>> Handle(GetPatientDataQuery request, CancellationToken cancellationToken)
    {
        // Start with base query - all non-deleted patients
        var query = _repository.GetQueryable()
            .Where(x => !x.IsDeleted);

        // Apply filters
        query = _queryBuilder.ApplyFilters(query, request.QueryRequest.Request.Filters);

        // Apply sorting
        query = _queryBuilder.ApplySorting(query, request.QueryRequest.Request.Sort);

        // Apply pagination and get results
        var pagedEntities = await _queryBuilder.ApplyPaginationAsync(query, request.QueryRequest.Request.Pagination);

        // Map to DTOs
        var mappedData = _mapper.Map<IEnumerable<PatientDto>>(pagedEntities.Data);

        // Create paged result with mapped data
        return new PagedResult<PatientDto>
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
            "MRN",
            "NationalID",
            "PassportNumber",
            "IdentifierType",
            "FirstNameAr",
            "MiddleNameAr", 
            "LastNameAr",
            "FirstNameEn",
            "MiddleNameEn",
            "LastNameEn",
            "FullNameAr",
            "FullNameEn",
            "Gender",
            "BirthDate",
            "MaritalStatus",
            "Nationality",
            "BloodGroup",
            "Mobile",
            "Phone",
            "Email",
            "City",
            "State",
            "Country",
            "IsActive",
            "CreatedAt",
            "UpdatedAt"
        };
    }

    private static List<string> GetAvailableSortFields()
    {
        return new List<string>
        {
            "MRN",
            "FirstNameEn",
            "LastNameEn",
            "FirstNameAr",
            "LastNameAr",
            "Gender",
            "BirthDate",
            "Nationality",
            "BloodGroup",
            "Mobile",
            "City",
            "IsActive",
            "CreatedAt",
            "UpdatedAt"
        };
    }
}