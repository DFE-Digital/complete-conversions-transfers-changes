using Dfe.Complete.Domain.Entities;

namespace Dfe.Complete.Application.Projects.Commands.TaskData;

public static class PrivateFinanceInitiativeTaskDataUpdater
{
    public static void Apply(UpdatePrivateFinanceInitiativeTaskCommand request, IPrivateFinanceInitiativeTaskData tasksData)
    {
        tasksData.PrivateFinanceInitiativeNotApplicable = request.NotApplicable;

        if (request.NotApplicable == true)
        {
            tasksData.PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted = null;
            tasksData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted = null;
            tasksData.PrivateFinanceInitiativeReceived = null;
            tasksData.PrivateFinanceInitiativeDocumentsSentToSOPUForClearance = null;
            tasksData.PrivateFinanceInitiativeCleared = null;
            tasksData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder = null;
            tasksData.PrivateFinanceInitiativeSignedByAllStakeholders = null;
            tasksData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder = null;
        }
        else
        {
            tasksData.PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted =
                request.SupplementaryFundingAgreementPfiClausesInserted;
            tasksData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted =
                request.MasterFundingAgreementPfiClausesInserted;
            tasksData.PrivateFinanceInitiativeReceived = request.Received;
            tasksData.PrivateFinanceInitiativeDocumentsSentToSOPUForClearance = request.DocumentsSentToSOPUForClearance;
            tasksData.PrivateFinanceInitiativeCleared = request.Cleared;
            tasksData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder = request.DraftSaved;
            tasksData.PrivateFinanceInitiativeSignedByAllStakeholders = request.SignedByAllStakeHolders;
            tasksData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder =
                request.FinalVersionSavedInSharepointFolder;
        }
    }
}