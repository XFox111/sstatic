using System.Reflection;
using SStatic.OpenApi;

namespace SStatic.Endpoints;

public static partial class ApiEndpoints
{
	private static IEndpointConventionBuilder MapGetVersion(this IEndpointRouteBuilder builder) =>
		builder.MapGet("/version", () =>
		{
			Assembly assembly = Assembly.GetEntryAssembly()!;

			Dictionary<string, string?> metadata = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
				.Select(attr => new KeyValuePair<string, string?>(attr.Key, attr.Value)).ToDictionary();

			return Results.Json(new VersionResponse(
				Version: metadata["version"] ?? "0.0.0",
				Commit: metadata["commit"] ?? "unknown",
				Date: metadata["date"] ?? "unknown"
			));
		})
			.AllowAnonymous()
			.WithTags("Public")
			.WithName("GetVersion")
			.WithSummary("Get version information")
			.WithDescription("Retrieve version information (number, commit, date) for the current build")
			.WithStatusCode<VersionResponse>(StatusCodes.Status200OK);
}
