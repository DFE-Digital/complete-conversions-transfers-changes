using Dfe.Complete.Domain.Entities;

namespace Dfe.Complete.Application.Projects.Commands.TaskData;

public static class PrivateFinanceInitiativeTaskDataUpdater
{
    public static void Apply(UpdatePrivateFinanceInitiativeTaskCommand request, IPrivateFinanceInitiativeTaskData tasksData) =>
        Apply(
            tasksData,
            request.NotApplicable,
            request.SupplementaryFundingAgreementPfiClausesInserted,
            request.MasterFundingAgreementPfiClausesInserted,
            request.Received,
            request.DocumentsSentToSOPUForClearance,
            request.Cleared,
            request.DraftSaved,
            request.SignedByAllStakeHolders,
            request.FinalVersionSavedInSharepointFolder);

    public static void Apply(
        IPrivateFinanceInitiativeTaskData tasksData,
        bool? notApplicable,
        bool? supplementaryFundingAgreementPfiClausesInserted,
        bool? masterFundingAgreementPfiClausesInserted,
        bool? received,
        bool? documentsSentToSopuForClearance,
        bool? cleared,
        bool? draftSaved,
        bool? signedByAllStakeholders,
        bool? finalVersionSavedInSharepointFolder)
    {
        tasksData.PrivateFinanceInitiativeNotApplicable = notApplicable;

        if (notApplicable == true)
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
                supplementaryFundingAgreementPfiClausesInserted;
            tasksData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted =
                masterFundingAgreementPfiClausesInserted;
            tasksData.PrivateFinanceInitiativeReceived = received;
            tasksData.PrivateFinanceInitiativeDocumentsSentToSOPUForClearance = documentsSentToSopuForClearance;
            tasksData.PrivateFinanceInitiativeCleared = cleared;
            tasksData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder = draftSaved;
            tasksData.PrivateFinanceInitiativeSignedByAllStakeholders = signedByAllStakeholders;
            tasksData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder = finalVersionSavedInSharepointFolder;
        }
    }
}