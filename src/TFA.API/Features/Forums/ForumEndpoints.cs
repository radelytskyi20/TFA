using Microsoft.AspNetCore.Http.HttpResults;
using TFA.Storage.Database;
using Microsoft.EntityFrameworkCore;

namespace TFA.API.Features.Forums;

public static class ForumEndpoints
{
    extension(IEndpointRouteBuilder app)
    {
        public void MapForumEndpoints()
        {
            app.MapGet("/api/forums", GetForumsAsync).RequireAuthorization();
        }
    }

    private static async Task<Ok<List<ForumResponse>>> GetForumsAsync(
        ApplicationDbContext db,
        CancellationToken cancellationToken)
    {
        var forums = await db.Forums
            .Select(forum => new ForumResponse(forum.ForumId, forum.Title))
            .ToListAsync(cancellationToken);

        return TypedResults.Ok(forums);
    }
}
