using Dfe.Complete.Domain.Entities;

namespace Dfe.Complete.Api.Tests.Integration.Controllers.TasksDataController;

internal static class PrivateFinanceInitiativeTaskDataAssertions
{
    internal static void AssertAllFieldsCompleted(IPrivateFinanceInitiativeTaskData taskData)
    {
        Assert.NotNull(taskData);
        Assert.False(taskData.PrivateFinanceInitiativeNotApplicable);
        Assert.True(taskData.PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted);
        Assert.True(taskData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted);
        Assert.True(taskData.PrivateFinanceInitiativeReceived);
        Assert.True(taskData.PrivateFinanceInitiativeCleared);
        Assert.True(taskData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder);
        Assert.True(taskData.PrivateFinanceInitiativeSignedByAllStakeholders);
        Assert.True(taskData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder);
    }

    internal static void AssertFieldsClearedWhenNotApplicable(IPrivateFinanceInitiativeTaskData taskData)
    {
        Assert.NotNull(taskData);
        Assert.True(taskData.PrivateFinanceInitiativeNotApplicable);
        Assert.Null(taskData.PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted);
        Assert.Null(taskData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted);
        Assert.Null(taskData.PrivateFinanceInitiativeReceived);
        Assert.Null(taskData.PrivateFinanceInitiativeCleared);
        Assert.Null(taskData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder);
        Assert.Null(taskData.PrivateFinanceInitiativeSignedByAllStakeholders);
        Assert.Null(taskData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder);
    }
}