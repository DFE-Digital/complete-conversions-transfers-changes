using Dfe.Complete.Application.Projects.Models;
using Dfe.Complete.Domain.Enums;

namespace Dfe.Complete.Application.Tests.Models
{
    public class ProjectDtoTests
    {
        private const string PrepareBaseUrl = "https://prepare-conversions.education.gov.uk";

        [Fact]
        public void GetPrepareProjectUrl_ShouldReturnNull_WhenPrepareIdHasNoValue()
        {
            var projectDto = new ProjectDto { PrepareId = null, Type = ProjectType.Conversion };
            var url = projectDto.GetPrepareProjectUrl(PrepareBaseUrl);
            Assert.Null(url);
        }

        [Fact]
        public void GetPrepareProjectUrl_ShouldReturnNull_WhenPrepareIdHasNoValue_RegardlessOfProjectType()
        {
            var projectDto = new ProjectDto { PrepareId = null, Type = ProjectType.Transfer };
            var url = projectDto.GetPrepareProjectUrl(PrepareBaseUrl);
            Assert.Null(url);
        }

        [Fact]
        public void GetPrepareProjectUrl_ShouldLinkToTaskList_WhenProjectIsAConversion()
        {
            var projectDto = new ProjectDto { PrepareId = 123, Type = ProjectType.Conversion };
            var url = projectDto.GetPrepareProjectUrl(PrepareBaseUrl);
            Assert.Equal($"{PrepareBaseUrl}/task-list/123", url);
        }

        [Fact]
        public void GetPrepareProjectUrl_ShouldLinkToTransferProject_WhenProjectIsATransfer()
        {
            var projectDto = new ProjectDto { PrepareId = 456, Type = ProjectType.Transfer };
            var url = projectDto.GetPrepareProjectUrl(PrepareBaseUrl);
            Assert.Equal($"{PrepareBaseUrl}/transfers/project/456", url);
        }

        [Theory]
        [InlineData(ProjectType.Conversion, "task-list/789")]
        [InlineData(ProjectType.Transfer, "transfers/project/789")]
        public void GetPrepareProjectUrl_ShouldNavigateToTheIntendedPlace_BasedOnProjectType(ProjectType type, string expectedPath)
        {
            var projectDto = new ProjectDto { PrepareId = 789, Type = type };
            var url = projectDto.GetPrepareProjectUrl(PrepareBaseUrl);
            Assert.Equal($"{PrepareBaseUrl}/{expectedPath}", url);
        }
    }
}
