using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Doctors.Commands;
using HIS.Practitioners.Contracts.Doctors;
using HIS.Practitioners.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Handlers;

public class CreateDoctorAttachmentHandler : IRequestHandler<CreateDoctorAttachmentCommand, DoctorAttachmentDto>
{
    private readonly IDoctorAttachmentRepository _repository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public CreateDoctorAttachmentHandler(
        IDoctorAttachmentRepository repository,
        IDoctorRepository doctorRepository,
        IMapper mapper)
    {
        _repository = repository;
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<DoctorAttachmentDto> Handle(CreateDoctorAttachmentCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetByIdAsync(request.Attachment.DoctorId, cancellationToken);
        if (doctor == null)
            throw new InvalidOperationException($"Doctor with ID '{request.Attachment.DoctorId}' not found");

        var entity = _mapper.Map<DoctorAttachment>(request.Attachment);
        entity.UploadedAt = DateTime.UtcNow;
        var created = await _repository.AddAsync(entity, cancellationToken);

        return _mapper.Map<DoctorAttachmentDto>(created);
    }
}
