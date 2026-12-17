using AutoFixture.Xunit2;
using Dfe.Complete.Application.Projects.Interfaces;
using Dfe.Complete.Application.Projects.Queries.GetProject;
using Dfe.Complete.Domain.Enums;
using Dfe.Complete.Tests.Common.Customizations.Behaviours;
using Dfe.Complete.Tests.Common.Customizations.Models;
using GovUK.Dfe.CoreLibs.Testing.AutoFixture.Attributes;
using GovUK.Dfe.CoreLibs.Testing.AutoFixture.Customizations;
using MockQueryable;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Dfe.Complete.Application.Tests.QueryHandlers.Project
{
    public class GetProjectByPrepareIdQueryHandlerTests
    {
        [Theory]
        [CustomAutoData(typeof(DateOnlyCustomization), typeof(ProjectCustomization), typeof(IgnoreVirtualMembersCustomisation))]
        public async Task Handle_ShouldReturnProjectId_WhenActiveProjectMatchesPrepareId(
            [Frozen] IProjectReadRepository mockProjectRepository,
            GetProjectByPrepareIdQueryHandler handler,
            Domain.Entities.Project project)
        {
            project.State = ProjectState.Active;
            project.PrepareId = 12345;

            var queryableProjects = new List<Domain.Entities.Project> { project }.AsQueryable().BuildMock();
            mockProjectRepository.ProjectsNoIncludes.Returns(queryableProjects);

            var query = new GetProjectByPrepareIdQuery(12345);
            var result = await handler.Handle(query, CancellationToken.None);
            
            Assert.True(result.IsSuccess);
            Assert.Equal(project.Id, result.Value);
        }

        [Theory]
        [CustomAutoData(typeof(DateOnlyCustomization), typeof(ProjectCustomization), typeof(IgnoreVirtualMembersCustomisation))]
        public async Task Handle_ShouldReturnProjectId_WhenInactiveProjectMatchesPrepareId(
            [Frozen] IProjectReadRepository mockProjectRepository,
            GetProjectByPrepareIdQueryHandler handler,
            Domain.Entities.Project project)
        {
            project.State = ProjectState.Inactive;
            project.PrepareId = 777;

            var queryableProjects = new List<Domain.Entities.Project> { project }.AsQueryable().BuildMock();
            mockProjectRepository.ProjectsNoIncludes.Returns(queryableProjects);

            var query = new GetProjectByPrepareIdQuery(777);
            var result = await handler.Handle(query, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal(project.Id, result.Value);
        }

        [Theory]
        [CustomAutoData(typeof(DateOnlyCustomization), typeof(ProjectCustomization), typeof(IgnoreVirtualMembersCustomisation))]
        public async Task Handle_ShouldSucceedAndReturnNull_WhenNoProjectMatchesPrepareId(
            [Frozen] IProjectReadRepository mockProjectRepository,
            GetProjectByPrepareIdQueryHandler handler,
            Domain.Entities.Project project)
        {
            project.State = ProjectState.Active;
            project.PrepareId = 1;

            var queryableProjects = new List<Domain.Entities.Project> { project }.AsQueryable().BuildMock();
            mockProjectRepository.ProjectsNoIncludes.Returns(queryableProjects);

            var query = new GetProjectByPrepareIdQuery(999);
            var result = await handler.Handle(query, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Null(result.Value);
        }

        [Theory]
        [CustomAutoData(typeof(DateOnlyCustomization), typeof(ProjectCustomization), typeof(IgnoreVirtualMembersCustomisation))]
        public async Task Handle_ShouldSucceedAndReturnNull_WhenMatchingProjectIsNotInAnAllowedState(
            [Frozen] IProjectReadRepository mockProjectRepository,
            GetProjectByPrepareIdQueryHandler handler,
            Domain.Entities.Project project)
        {
            project.State = ProjectState.Deleted;
            project.PrepareId = 555;

            var queryableProjects = new List<Domain.Entities.Project> { project }.AsQueryable().BuildMock();
            mockProjectRepository.ProjectsNoIncludes.Returns(queryableProjects);

            var query = new GetProjectByPrepareIdQuery(555);
            var result = await handler.Handle(query, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Null(result.Value);
        }

        [Theory]
        [CustomAutoData(typeof(DateOnlyCustomization), typeof(ProjectCustomization), typeof(IgnoreVirtualMembersCustomisation))]
        public async Task Handle_ShouldReturnFailure_WhenRepositoryThrowsException(
            [Frozen] IProjectReadRepository mockProjectRepository,
            GetProjectByPrepareIdQueryHandler handler)
        {
            var expectedErrorMessage = "Repository error";
            mockProjectRepository.ProjectsNoIncludes.Throws(new Exception(expectedErrorMessage));

            var query = new GetProjectByPrepareIdQuery(123);
            var result = await handler.Handle(query, CancellationToken.None);
            
            Assert.False(result.IsSuccess);
            Assert.Equal(expectedErrorMessage, result.Error);
        }
    }
}