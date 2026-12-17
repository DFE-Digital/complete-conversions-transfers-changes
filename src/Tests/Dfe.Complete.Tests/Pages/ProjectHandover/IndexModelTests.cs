using AutoFixture.Xunit2;
using Dfe.Complete.Application.Common.Models;
using Dfe.Complete.Application.Projects.Queries.GetProject;
using Dfe.Complete.Configuration;
using Dfe.Complete.Constants;
using Dfe.Complete.Domain.ValueObjects;
using Dfe.Complete.Pages.ProjectHandover;
using Dfe.Complete.Tests.Common.Customizations.Behaviours;
using GovUK.Dfe.CoreLibs.Testing.AutoFixture.Attributes;
using GovUK.Dfe.CoreLibs.Testing.AutoFixture.Customizations;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Dfe.Complete.Tests.Pages.ProjectHandover;

public class IndexModelTests
{
    private static IndexModel CreateModel(
        ISender sender,
        ILogger<IndexModel> logger,
        int refreshIntervalSeconds = 15,
        int timeoutThresholdSeconds = 90)
    {
        var options = Options.Create(new ProjectHandoverOptions
        {
            RefreshIntervalSeconds = refreshIntervalSeconds,
            TimeoutThresholdSeconds = timeoutThresholdSeconds
        });

        return new IndexModel(sender, options, logger)
        {
            PageContext = new PageContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Theory]
    [CustomAutoData(typeof(DateOnlyCustomization), typeof(IgnoreVirtualMembersCustomisation))]
    public async Task OnGetAsync_ShouldRedirectToHandoverCheck_WhenProjectHasBeenCreatedInComplete(
        [Frozen] ISender sender,
        [Frozen] ILogger<IndexModel> logger)
    {
        var projectId = new ProjectId(Guid.NewGuid());
        sender.Send(Arg.Any<GetProjectByPrepareIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<ProjectId?>.Success(projectId));

        var model = CreateModel(sender, logger);
        var result = await model.OnGetAsync(prepareId: 42, startedAt: null, CancellationToken.None);

        var redirectResult = Assert.IsType<RedirectResult>(result);
        Assert.Equal(string.Format(RouteConstants.ProjectsHandoverCheck, projectId.Value), redirectResult.Url);
    }

    [Theory]
    [CustomAutoData(typeof(DateOnlyCustomization), typeof(IgnoreVirtualMembersCustomisation))]
    public async Task OnGetAsync_ShouldReturnWaitingPage_WhenProjectHasNotYetBeenCreated(
        [Frozen] ISender sender,
        [Frozen] ILogger<IndexModel> logger)
    {
        sender.Send(Arg.Any<GetProjectByPrepareIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<ProjectId?>.Success(null));

        var model = CreateModel(sender, logger, refreshIntervalSeconds: 15, timeoutThresholdSeconds: 90);
        var result = await model.OnGetAsync(prepareId: 42, startedAt: null, CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.False(model.HasTimedOut);
        Assert.Equal(15, model.RefreshIntervalSeconds);
        Assert.StartsWith("/project-handover/42?startedAt=", model.RefreshUrl);
    }

    [Theory]
    [CustomAutoData(typeof(DateOnlyCustomization), typeof(IgnoreVirtualMembersCustomisation))]
    public async Task OnGetAsync_ShouldReturnTimedOutState_WhenElapsedTimeExceedsThreshold(
        [Frozen] ISender sender,
        [Frozen] ILogger<IndexModel> logger)
    {
        sender.Send(Arg.Any<GetProjectByPrepareIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<ProjectId?>.Success(null));

        var model = CreateModel(sender, logger, timeoutThresholdSeconds: 90);
        var startedAt = DateTimeOffset.UtcNow.AddSeconds(-200).ToUnixTimeSeconds();

        var result = await model.OnGetAsync(prepareId: 42, startedAt: startedAt, CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.True(model.HasTimedOut);
    }

    [Theory]
    [CustomAutoData(typeof(DateOnlyCustomization), typeof(IgnoreVirtualMembersCustomisation))]
    public async Task OnGetAsync_ShouldNotTimeOut_WhenElapsedTimeIsWithinThreshold(
        [Frozen] ISender sender,
        [Frozen] ILogger<IndexModel> logger)
    {
        sender.Send(Arg.Any<GetProjectByPrepareIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<ProjectId?>.Success(null));

        var model = CreateModel(sender, logger, timeoutThresholdSeconds: 90);
        var startedAt = DateTimeOffset.UtcNow.AddSeconds(-10).ToUnixTimeSeconds();

        var result = await model.OnGetAsync(prepareId: 42, startedAt: startedAt, CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.False(model.HasTimedOut);
    }

    [Theory]
    [CustomAutoData(typeof(DateOnlyCustomization), typeof(IgnoreVirtualMembersCustomisation))]
    public async Task OnGetAsync_ShouldPreserveOriginalStartedAt_InRefreshUrl(
        [Frozen] ISender sender,
        [Frozen] ILogger<IndexModel> logger)
    {
        sender.Send(Arg.Any<GetProjectByPrepareIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<ProjectId?>.Success(null));

        var model = CreateModel(sender, logger);
        var startedAt = DateTimeOffset.UtcNow.AddSeconds(-30).ToUnixTimeSeconds();

        await model.OnGetAsync(prepareId: 42, startedAt: startedAt, CancellationToken.None);

        Assert.Equal($"/project-handover/42?startedAt={startedAt}", model.RefreshUrl);
    }

    [Theory]
    [CustomAutoData(typeof(DateOnlyCustomization), typeof(IgnoreVirtualMembersCustomisation))]
    public async Task OnGetAsync_ShouldSetNoStoreCacheHeaders_SoBackNavigationCannotServeAStalePage(
        [Frozen] ISender sender,
        [Frozen] ILogger<IndexModel> logger)
    {
        sender.Send(Arg.Any<GetProjectByPrepareIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<ProjectId?>.Success(null));

        var model = CreateModel(sender, logger);

        await model.OnGetAsync(prepareId: 42, startedAt: null, CancellationToken.None);

        var headers = model.HttpContext.Response.Headers;
        Assert.Contains("no-store", headers["Cache-Control"].ToString());
        Assert.Equal("no-cache", headers["Pragma"].ToString());
        Assert.Equal("0", headers["Expires"].ToString());
    }

    [Theory]
    [CustomAutoData(typeof(DateOnlyCustomization), typeof(IgnoreVirtualMembersCustomisation))]
    public async Task OnGetAsync_ShouldNotThrowAndShouldContinueWaiting_WhenLookupFails(
        [Frozen] ISender sender,
        [Frozen] ILogger<IndexModel> logger)
    {
        sender.Send(Arg.Any<GetProjectByPrepareIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<ProjectId?>.Failure("Something went wrong"));

        var model = CreateModel(sender, logger);

        var result = await model.OnGetAsync(prepareId: 42, startedAt: null, CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.False(model.HasTimedOut);
    }
}