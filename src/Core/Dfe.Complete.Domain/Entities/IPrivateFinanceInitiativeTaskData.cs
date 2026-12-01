namespace Dfe.Complete.Domain.Entities;

public interface IPrivateFinanceInitiativeTaskData
{
    bool? PrivateFinanceInitiativeNotApplicable { get; set; }

    bool? PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted { get; set; }

    bool? PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted { get; set; }

    bool? PrivateFinanceInitiativeReceived { get; set; }

    bool? PrivateFinanceInitiativeDocumentsSentToSOPUForClearance { get; set; }

    bool? PrivateFinanceInitiativeCleared { get; set; }

    bool? PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder { get; set; }

    bool? PrivateFinanceInitiativeSignedByAllStakeholders { get; set; }

    bool? PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder { get; set; }
}