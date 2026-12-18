using Dfe.Complete.Application.Projects.Queries.GetProject;
using Dfe.Complete.Configuration;
using Dfe.Complete.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Dfe.Complete.Pages.ProjectHandover
{
    public class IndexModel(ISender sender, IOptions<ProjectHandoverOptions> options, ILogger<IndexModel> logger) : PageModel
    {
        private readonly ProjectHandoverOptions _options = options.Value;

        public int RefreshIntervalSeconds => _options.RefreshIntervalSeconds;
        public bool HasTimedOut { get; private set; }
        public string RefreshUrl { get; private set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int prepareId, long? startedAt, CancellationToken cancellationToken)
        {
            var startedAtUnixSeconds = startedAt ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var result = await sender.Send(new GetProjectByPrepareIdQuery(prepareId), cancellationToken);

            if (!result.IsSuccess)
            {
                logger.LogError("Error looking up project for PrepareId {PrepareId}: {Error}", prepareId, result.Error);
            }

            var projectId = result.Value;
            if (projectId is not null)
            {
                return Redirect(string.Format(RouteConstants.ProjectsHandoverCheck, projectId.Value));
            }

            var elapsedSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - startedAtUnixSeconds;
            HasTimedOut = elapsedSeconds >= _options.TimeoutThresholdSeconds;
            RefreshUrl = $"{string.Format(RouteConstants.ProjectHandover, prepareId)}?startedAt={startedAtUnixSeconds}";
            Response.Headers.Append("Refresh", $"{RefreshIntervalSeconds};url={RefreshUrl}");

            return Page();
        }
    }
}