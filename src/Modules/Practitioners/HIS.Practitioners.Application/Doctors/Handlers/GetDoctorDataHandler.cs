using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Doctors.Queries;
using HIS.Practitioners.Contracts.Doctors;
using HIS.Practitioners.Domain;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Practitioners.Application.Doctors.Handlers;

public class GetDoctorDataHandler : IRequestHandler<GetDoctorDataQuery, PagedResult<DoctorDto>>
{
    private readonly IDoctorRepository _repository;
    private readonly IQueryBuilderService _queryBuilder;
    private readonly IMapper _mapper;

    public GetDoctorDataHandler(
        IDoctorRepository repository,
        IQueryBuilderService queryBuilder,
        IMapper mapper)
    {
        _repository = repository;
        _queryBuilder = queryBuilder;
        _mapper = mapper;
    }

        public async Task<PagedResult<DoctorDto>> Handle(GetDoctorDataQuery request, CancellationToken cancellationToken)
    {
        // Start with base query - all non-deleted doctors with includes
        var query = _repository.GetQueryable()
            .Where(x => !x.IsDeleted)
            .Include(x => x.User)
            .Include(x => x.Branch)
            .Include(x => x.Specialty)
            .Include(x => x.Gender)
            .Include(x => x.LicenseType)
            .Include(x => x.SubSpecialty)
            .Include(x => x.Department)
            .AsQueryable();

        // Apply filters
        query = _queryBuilder.ApplyFilters(query, request.QueryRequest.Request.Filters);

        // Apply sorting
        query = _queryBuilder.ApplySorting(query, request.QueryRequest.Request.Sort);

        // Apply pagination and get results
        var pagedEntities = await _queryBuilder.ApplyPaginationAsync(query, request.QueryRequest.Request.Pagination);

        // Map to DTOs
        var mappedData = _mapper.Map<IEnumerable<DoctorDto>>(pagedEntities.Data);

        // Create paged result with mapped data
        return new PagedResult<DoctorDto>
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
                { "availableFilters", new List<string> { "LicenseNumber", "SpecialtyId", "BranchId", "DepartmentId", "GenderId", "IsActive", "IsNphiesEnabled", "FirstNameEn", "LastNameEn" } },
                { "availableSortFields", new List<string> { "LicenseNumber", "FirstNameEn", "LastNameEn", "IsActive", "CreatedAt" } }
            }
        };
    }
}