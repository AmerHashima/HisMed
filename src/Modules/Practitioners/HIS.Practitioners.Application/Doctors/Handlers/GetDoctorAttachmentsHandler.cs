using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Doctors.Queries;
using HIS.Practitioners.Contracts.Doctors;
using AutoMapper;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Handlers;

public class GetDoctorAttachmentsHandler : IRequestHandler<GetDoctorAttachmentsQuery, IEnumerable<DoctorAttachmentDto>>
{
    private readonly IDoctorAttachmentRepository _repository;
    private readonly IMapper _mapper;

    public GetDoctorAttachmentsHandler(IDoctorAttachmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DoctorAttachmentDto>> Handle(GetDoctorAttachmentsQuery request, CancellationToken cancellationToken)
    {
        var attachments = await _repository.GetByDoctorIdAsync(request.DoctorId, cancellationToken);
        return _mapper.Map<IEnumerable<DoctorAttachmentDto>>(attachments);
    }
}
