using Dfe.Complete.Application.Common.Models;
using Dfe.Complete.Application.Notes.Interfaces;
using Dfe.Complete.Application.Projects.Interfaces;
using Dfe.Complete.Domain.Entities;
using Dfe.Complete.Domain.Enums;
using Dfe.Complete.Domain.ValueObjects;
using Dfe.Complete.Utils.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Dfe.Complete.Application.Projects.Commands.TaskData
{
    public record UpdatePrivateFinanceInitiativeTaskCommand(
        TaskDataId TaskDataId,
        [Required] ProjectType? ProjectType,
        bool? NotApplicable,
        bool? SupplementaryFundingAgreementPfiClausesInserted,
        bool? MasterFundingAgreementPfiClausesInserted,
        bool? Received,
        bool? DocumentsSentToSOPUForClearance,
        bool? Cleared,
        bool? DraftSaved,
        bool? SignedByAllStakeHolders,
        bool? FinalVersionSavedInSharepointFolder
    ) : IRequest<Result<bool>>;

    internal class UpdatePrivateFinanceInitiativeTaskCommandHandler(
        ITaskDataReadRepository taskDataReadRepository,
        ITaskDataWriteRepository taskDataWriteRepository)
        : IRequestHandler<UpdatePrivateFinanceInitiativeTaskCommand, Result<bool>>
    {
        public async Task<Result<bool>> Handle(UpdatePrivateFinanceInitiativeTaskCommand request, CancellationToken cancellationToken)
        {
            if (request.ProjectType == ProjectType.Conversion)
            {
                await UpdateConversionTaskDataAsync(request.TaskDataId, request, cancellationToken);
            }
            else if (request.ProjectType == ProjectType.Transfer)
            {
                await UpdateTransferTaskDataAsync(request.TaskDataId, request, cancellationToken);
            }

            return Result<bool>.Success(true);
        }

        private async Task UpdateConversionTaskDataAsync(
            TaskDataId taskDataId,
            UpdatePrivateFinanceInitiativeTaskCommand request,
            CancellationToken cancellationToken)
        {
            var tasksData = await taskDataReadRepository.ConversionTaskData.FirstOrDefaultAsync(
                p => p.Id == taskDataId,
                cancellationToken)
                ?? throw new NotFoundException($"Conversion task data {taskDataId} not found.");

            PrivateFinanceInitiativeTaskDataUpdater.Apply(request, tasksData);

            await taskDataWriteRepository.UpdateConversionAsync(tasksData, DateTime.UtcNow, cancellationToken);
        }

        private async Task UpdateTransferTaskDataAsync(
            TaskDataId taskDataId,
            UpdatePrivateFinanceInitiativeTaskCommand request,
            CancellationToken cancellationToken)
        {
            var tasksData = await taskDataReadRepository.TransferTaskData.FirstOrDefaultAsync(
                p => p.Id == taskDataId,
                cancellationToken)
                ?? throw new NotFoundException($"Transfer task data {taskDataId} not found.");

            PrivateFinanceInitiativeTaskDataUpdater.Apply(request, tasksData);

            await taskDataWriteRepository.UpdateTransferAsync(tasksData, DateTime.UtcNow, cancellationToken);
        }
    }
}