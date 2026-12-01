using Dfe.Complete.Application.Projects.Commands.TaskData;
using Dfe.Complete.Domain.Entities;
using Dfe.Complete.Domain.Enums;
using Dfe.Complete.Domain.ValueObjects;

namespace Dfe.Complete.Application.Tests.CommandHandlers.TaskData;

public class PrivateFinanceInitiativeTaskDataUpdaterTests
{
  public static IEnumerable<object[]> TaskDataEntityTypes() =>
  [
    [typeof(ConversionTasksData)],
    [typeof(TransferTasksData)]
  ];

  private static IPrivateFinanceInitiativeTaskData CreateTaskData(Type taskDataType)
  {
    var id = new TaskDataId(Guid.NewGuid());
    var now = DateTime.UtcNow;

    return taskDataType == typeof(ConversionTasksData)
      ? new ConversionTasksData(id, now, now)
      : new TransferTasksData(id, now, now, false, false, false);
  }

  private static UpdatePrivateFinanceInitiativeTaskCommand CreateCommand(
    TaskDataId id,
    ProjectType projectType,
    bool? notApplicable,
    bool? supplementary = true,
    bool? master = true,
    bool? received = true,
    bool? cleared = true,
    bool? draftSaved = true,
    bool? signed = true,
    bool? final = true) =>
    new(
      id,
      projectType,
      notApplicable,
      supplementary,
      master,
      received,
      DocumentsSentToSOPUForClearance: true,
      cleared,
      draftSaved,
      signed,
      final);

  [Theory]
  [MemberData(nameof(TaskDataEntityTypes))]
  public void Apply_ShouldSetAllFields_WhenNotApplicableIsFalse(Type taskDataType)
  {
    var tasksData = CreateTaskData(taskDataType);
    var id = tasksData is ConversionTasksData conversion
      ? conversion.Id
      : ((TransferTasksData)tasksData).Id;
    var projectType = taskDataType == typeof(ConversionTasksData) ? ProjectType.Conversion : ProjectType.Transfer;

    PrivateFinanceInitiativeTaskDataUpdater.Apply(
      CreateCommand(id, projectType, notApplicable: false, master: false),
      tasksData);

    Assert.False(tasksData.PrivateFinanceInitiativeNotApplicable);
    Assert.True(tasksData.PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted);
    Assert.False(tasksData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted);
    Assert.True(tasksData.PrivateFinanceInitiativeReceived);
    Assert.True(tasksData.PrivateFinanceInitiativeDocumentsSentToSOPUForClearance);
    Assert.True(tasksData.PrivateFinanceInitiativeCleared);
    Assert.True(tasksData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder);
    Assert.True(tasksData.PrivateFinanceInitiativeSignedByAllStakeholders);
    Assert.True(tasksData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder);
  }

  [Theory]
  [MemberData(nameof(TaskDataEntityTypes))]
  public void Apply_ShouldClearOtherFields_WhenNotApplicableIsTrue(Type taskDataType)
  {
    var tasksData = CreateTaskData(taskDataType);
    tasksData.PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted = true;
    tasksData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted = true;
    tasksData.PrivateFinanceInitiativeReceived = true;
    tasksData.PrivateFinanceInitiativeDocumentsSentToSOPUForClearance = true;
    tasksData.PrivateFinanceInitiativeCleared = true;
    tasksData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder = true;
    tasksData.PrivateFinanceInitiativeSignedByAllStakeholders = true;
    tasksData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder = true;

    var id = tasksData is ConversionTasksData conversion
      ? conversion.Id
      : ((TransferTasksData)tasksData).Id;
    var projectType = taskDataType == typeof(ConversionTasksData) ? ProjectType.Conversion : ProjectType.Transfer;

    PrivateFinanceInitiativeTaskDataUpdater.Apply(
      CreateCommand(id, projectType, notApplicable: true),
      tasksData);

    Assert.True(tasksData.PrivateFinanceInitiativeNotApplicable);
    Assert.Null(tasksData.PrivateFinanceInitiativeSupplementaryFundingAgreementPfiClausesInserted);
    Assert.Null(tasksData.PrivateFinanceInitiativeMasterFundingAgreementPfiClausesInserted);
    Assert.Null(tasksData.PrivateFinanceInitiativeReceived);
    Assert.Null(tasksData.PrivateFinanceInitiativeDocumentsSentToSOPUForClearance);
    Assert.Null(tasksData.PrivateFinanceInitiativeCleared);
    Assert.Null(tasksData.PrivateFinanceInitiativeDraftSavedInTrustSharepointFolder);
    Assert.Null(tasksData.PrivateFinanceInitiativeSignedByAllStakeholders);
    Assert.Null(tasksData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder);
  }

  [Fact]
  public void Apply_ShouldMapFromCommand_ForConversionTaskData()
  {
    var id = new TaskDataId(Guid.NewGuid());
    var tasksData = new ConversionTasksData(id, DateTime.UtcNow, DateTime.UtcNow);
    var command = new UpdatePrivateFinanceInitiativeTaskCommand(
      id,
      ProjectType.Conversion,
      NotApplicable: false,
      SupplementaryFundingAgreementPfiClausesInserted: true,
      MasterFundingAgreementPfiClausesInserted: true,
      Received: true,
      DocumentsSentToSOPUForClearance: true,
      Cleared: true,
      DraftSaved: true,
      SignedByAllStakeHolders: true,
      FinalVersionSavedInSharepointFolder: true);

    PrivateFinanceInitiativeTaskDataUpdater.Apply(command, tasksData);

    Assert.False(tasksData.PrivateFinanceInitiativeNotApplicable);
    Assert.True(tasksData.PrivateFinanceInitiativeFinalVersionSavedInSharepointFolder);
  }
}