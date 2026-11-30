using AutoFixture;
using Dfe.Complete.Api.Tests.Integration.Customizations;
using Dfe.Complete.Client.Contracts;
using Dfe.Complete.Domain.Entities;
using Dfe.Complete.Infrastructure.Database;
using Dfe.Complete.Tests.Common.Constants;
using Dfe.Complete.Utils.Exceptions;
using GovUK.Dfe.CoreLibs.Testing.AutoFixture.Attributes;
using GovUK.Dfe.CoreLibs.Testing.Mocks.WebApplicationFactory;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Dfe.Complete.Api.Tests.Integration.Controllers.TasksDataController
{
    public class UpdatePrivateFinanceInitiativeTaskTests
    {
        private static UpdatePrivateFinanceInitiativeTaskCommand CreateCompletedCommand(TaskDataId taskDataId, ProjectType projectType) =>
            new()
            {
                TaskDataId = new TaskDataId { Value = taskDataId.Value },
                ProjectType = projectType,
                NotApplicable = false,
                SupplementaryFundingAgreementPfiClausesInserted = true,
                MasterFundingAgreementPfiClausesInserted = true,
                Received = true,
                Cleared = true,
                DraftSaved = true,
                SignedByAllStakeHolders = true,
                DocumentsSentToSOPUForClearance = true,
                FinalVersionSavedInSharepointFolder = true
            };

        private static void AssertAllPrivateFinanceInitiativeFieldsCompleted(IPrivateFinanceInitiativeTaskData taskData)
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

        private static void AssertPrivateFinanceInitiativeFieldsClearedWhenNotApplicable(IPrivateFinanceInitiativeTaskData taskData)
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
        [Theory]
        [CustomAutoData(
            typeof(CustomWebApplicationDbContextFactoryCustomization),
            typeof(ConversionTaskDataCustomization))]
        public async Task UpdatePrivateFinanceInitiativeTaskAsync_ShouldUpdate_ConversionTaskData(
            CustomWebApplicationDbContextFactory<Program> factory,
            ITasksDataClient tasksDataClient,
            IFixture fixture)
        {
            // Arrange
            factory.TestClaims = [new Claim(ClaimTypes.Role, ApiRoles.ReadRole), new Claim(ClaimTypes.Role, ApiRoles.UpdateRole), new Claim(ClaimTypes.Role, ApiRoles.WriteRole)];

            var dbContext = factory.GetDbContext<CompleteContext>();

            var taskData = fixture.Create<ConversionTasksData>();
            dbContext.ConversionTasksData.Add(taskData);

            await dbContext.SaveChangesAsync();

            var command = CreateCompletedCommand(
                new TaskDataId { Value = taskData.Id.Value }, 
                ProjectType.Conversion
            );

            // Act
            await tasksDataClient.UpdatePrivateFinanceInitiativeTaskAsync(command, default);

            // Assert
            dbContext.ChangeTracker.Clear();
            var existingTaskData = await dbContext.ConversionTasksData.SingleOrDefaultAsync(x => x.Id == taskData.Id);
            AssertAllPrivateFinanceInitiativeFieldsCompleted(existingTaskData!);
        }

        [Theory]
        [CustomAutoData(
            typeof(CustomWebApplicationDbContextFactoryCustomization),
            typeof(ConversionTaskDataCustomization))]
        public async Task UpdatePrivateFinanceInitiativeTaskAsync_ShouldUpdateNotApplicableOnly(
            CustomWebApplicationDbContextFactory<Program> factory,
            ITasksDataClient tasksDataClient,
            IFixture fixture)
        {
            // Arrange
            factory.TestClaims = [new Claim(ClaimTypes.Role, ApiRoles.ReadRole), new Claim(ClaimTypes.Role, ApiRoles.UpdateRole), new Claim(ClaimTypes.Role, ApiRoles.WriteRole)];

            var dbContext = factory.GetDbContext<CompleteContext>();

            var taskData = fixture.Create<ConversionTasksData>();
            dbContext.ConversionTasksData.Add(taskData);

            await dbContext.SaveChangesAsync();

            var command = new UpdatePrivateFinanceInitiativeTaskCommand
            {
                TaskDataId = new TaskDataId { Value = taskData.Id.Value },
                ProjectType = ProjectType.Conversion,
                NotApplicable = true,
                SupplementaryFundingAgreementPfiClausesInserted = true,
                MasterFundingAgreementPfiClausesInserted = true,
                Received = true,
                Cleared = true,
                SignedByAllStakeHolders = true,
                DocumentsSentToSOPUForClearance = true,
                FinalVersionSavedInSharepointFolder = true
            };

            // Act
            await tasksDataClient.UpdatePrivateFinanceInitiativeTaskAsync(command, default);

            // Assert
            dbContext.ChangeTracker.Clear();
            var existingTaskData = await dbContext.ConversionTasksData.SingleOrDefaultAsync(x => x.Id == taskData.Id);
            AssertPrivateFinanceInitiativeFieldsClearedWhenNotApplicable(existingTaskData!);
        }

        [Theory]
        [CustomAutoData(
            typeof(CustomWebApplicationDbContextFactoryCustomization),
            typeof(TransferTaskDataCustomization))]
        public async Task UpdatePrivateFinanceInitiativeTaskAsync_ShouldUpdate_TransferTaskData(
            CustomWebApplicationDbContextFactory<Program> factory,
            ITasksDataClient tasksDataClient,
            IFixture fixture)
        {
            // Arrange
            factory.TestClaims = [new Claim(ClaimTypes.Role, ApiRoles.ReadRole), new Claim(ClaimTypes.Role, ApiRoles.UpdateRole), new Claim(ClaimTypes.Role, ApiRoles.WriteRole)];

            var dbContext = factory.GetDbContext<CompleteContext>();

            var taskData = fixture.Create<TransferTasksData>();
            dbContext.TransferTasksData.Add(taskData);

            await dbContext.SaveChangesAsync();

            var command = CreateCompletedCommand(
                new TaskDataId { Value = taskData.Id.Value },
                ProjectType.Transfer
            );

            // Act
            await tasksDataClient.UpdatePrivateFinanceInitiativeTaskAsync(command, default);

            // Assert
            dbContext.ChangeTracker.Clear();
            var existingTaskData = await dbContext.TransferTasksData.SingleOrDefaultAsync(x => x.Id == taskData.Id);
            AssertAllPrivateFinanceInitiativeFieldsCompleted(existingTaskData!);
        }

        [Theory]
        [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization))]
        public async Task UpdatePrivateFinanceInitiativeTaskAsync_ShouldFail_WhenTaskDataIdNotMatched(
            CustomWebApplicationDbContextFactory<Program> factory,
            ITasksDataClient tasksDataClient)
        {
            // Arrange
            factory.TestClaims = [new Claim(ClaimTypes.Role, ApiRoles.ReadRole), new Claim(ClaimTypes.Role, ApiRoles.UpdateRole), new Claim(ClaimTypes.Role, ApiRoles.WriteRole)];

            var command = new UpdatePrivateFinanceInitiativeTaskCommand
            {
                TaskDataId = new TaskDataId { Value = Guid.NewGuid() },
                ProjectType = ProjectType.Conversion
            };

            // Act + Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => tasksDataClient.UpdatePrivateFinanceInitiativeTaskAsync(command, default));

            Assert.Contains($"Conversion task data TaskDataId {{ Value = {command.TaskDataId.Value} }} not found.", exception.Message);
        }
    }
}
