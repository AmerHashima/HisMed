using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Diagnoses.Commands;
using AutoMapper;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Diagnoses.Handlers
{
    public sealed class DeleteDiagnosesHandler : IRequestHandler<DeleteDiagnosisCommand, bool>
    {
        private readonly IDiagonsisRepository repository;

        public DeleteDiagnosesHandler( IDiagonsisRepository repository)
        {
            this.repository = repository;
        }
        public async Task<bool> Handle(DeleteDiagnosisCommand request, CancellationToken cancellationToken)
        {
            var diagonsis = await repository.GetByIdAsync(request.Oid);
            if (diagonsis is null)
            {
                return false;
            }
            await repository.DeleteAsync(request.Oid);
            return true;
        }
    }
}
