using Microsoft.EntityFrameworkCore;
using SStatic.OpenApi;

namespace SStatic.Shortener.Endpoints.Links;

public static partial class LinkEndpoints
{
	private static RouteHandlerBuilder MapResetVisits(this IEndpointRouteBuilder builder) =>
		builder.MapDelete("/visits", async (
			DatabaseContext context
		) =>
		{
			await context.ShortUrls.ExecuteUpdateAsync(entity => entity.SetProperty(i => i.Visits, 0));
			return Results.NoContent();
		})
			.WithName("ResetVisits")
			.WithSummary("Reset visits counter for all links")
			.WithDescription("Reset visits counter for all short links.")
			.WithStatusCode(StatusCodes.Status204NoContent, "Counters were reset.");
}
