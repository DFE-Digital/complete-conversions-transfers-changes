using Dfe.Complete.Domain.Entities;

namespace Dfe.Complete.Models
{
    public static class PrivateFinanceInitiativeTaskListStatus
    {
        public static TaskListStatus Calculate(IPrivateFinanceInitiativeTaskData taskData)
        {
            var notApplicable = taskData.PrivateFinanceInitiativeNotApplicable;
            var supplementaryFundingAgreementPfiClausesInserted =
                taskData.PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted;
            var masterFundingAgreementPfiClausesInserted =
                taskData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted;
            var received = taskData.PrivateFinanceInitiativeReceived;
            var cleared = taskData.PrivateFinanceInitiativeCleared;
            var draftSavedInTrustSharepointFolder = taskData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder;
            var signedByAllStakeholders = taskData.PrivateFinanceInitiativeSignedByAllStakeholders;
            var finalVersionSavedInSharepointFolder = taskData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder;

            if ((notApplicable is null or false) &&
                !supplementaryFundingAgreementPfiClausesInserted.HasValue &&
                !masterFundingAgreementPfiClausesInserted.HasValue &&
                (received is null or false) &&
                (cleared is null or false) &&
                (draftSavedInTrustSharepointFolder is null or false) &&
                (signedByAllStakeholders is null or false) &&
                (finalVersionSavedInSharepointFolder is null or false))
            {
                return TaskListStatus.NotStarted;
            }

            if (notApplicable == true)
            {
                return TaskListStatus.NotApplicable;
            }

            return supplementaryFundingAgreementPfiClausesInserted is true or false &&
                   masterFundingAgreementPfiClausesInserted is true or false &&
                   received == true &&
                   cleared == true &&
                   draftSavedInTrustSharepointFolder == true &&
                   signedByAllStakeholders == true &&
                   finalVersionSavedInSharepointFolder == true
                ? TaskListStatus.Completed
                : TaskListStatus.InProgress;
        }
    }
}