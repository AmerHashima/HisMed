using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Doctors.Commands;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Handlers;

public class DeleteDoctorAttachmentHandler : IRequestHandler<DeleteDoctorAttachmentCommand, bool>
{
    private readonly IDoctorAttachmentRepository _repository;

    public DeleteDoctorAttachmentHandler(IDoctorAttachmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteDoctorAttachmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
            return false;

        await _repository.DeleteAsync(request.Id, cancellationToken);
        return true;
    }
}
