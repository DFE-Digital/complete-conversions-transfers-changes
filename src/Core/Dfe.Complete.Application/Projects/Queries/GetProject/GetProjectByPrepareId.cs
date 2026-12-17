using Dfe.Complete.Application.Common.Models;
using Dfe.Complete.Application.Projects.Interfaces;
using Dfe.Complete.Application.Projects.Queries.QueryFilters;
using Dfe.Complete.Domain.Enums;
using Dfe.Complete.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dfe.Complete.Application.Projects.Queries.GetProject
{
    public record GetProjectByPrepareIdQuery(int PrepareId) : IRequest<Result<ProjectId?>>;

    public class GetProjectByPrepareIdQueryHandler(IProjectReadRepository projectReadRepository,
         ILogger<GetProjectByPrepareIdQueryHandler> logger)
        : IRequestHandler<GetProjectByPrepareIdQuery, Result<ProjectId?>>
    {
        public async Task<Result<ProjectId?>> Handle(GetProjectByPrepareIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await new StateQuery([ProjectState.Active, ProjectState.Inactive])
                    .Apply(projectReadRepository.ProjectsNoIncludes.Where(p => p.PrepareId == request.PrepareId))
                    .FirstOrDefaultAsync(cancellationToken);

                return Result<ProjectId?>.Success(result?.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Exception for {Name} Request - {@Request}", nameof(GetProjectByPrepareIdQueryHandler), request);
                return Result<ProjectId?>.Failure(ex.Message);
            }
        }
    }
}
