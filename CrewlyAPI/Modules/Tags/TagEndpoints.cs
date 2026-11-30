using CrewlyAPI.Modules.Tags.Requests;

namespace CrewlyAPI.Modules.Tags;

public static class TagEndpoints
{
    public static void MapTagEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/tags").WithTags("Tag");

        group.MapGet("", async ([AsParameters] GetTagsRequest request, ITagService service)
                =>
            {
                var results = await service.GetTagsAsync(request);

                return Results.Ok(new
                {
                    success = true,
                    tags = results
                });
            })
            .AllowAnonymous();
    }
}