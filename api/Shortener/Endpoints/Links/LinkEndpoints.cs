namespace SStatic.Shortener.Endpoints.Links;

/// <summary>
/// A collection of endpoints for managing short links.
/// </summary>
public static partial class LinkEndpoints
{
	/// <summary>
	/// Maps the link endpoints to the specified builder.
	/// </summary>
	/// <returns>The route group builder for the link endpoints.</returns>
	public static RouteGroupBuilder MapLinkEndpoints(this IEndpointRouteBuilder builder)
	{
		RouteGroupBuilder group = builder.MapGroup("/shortener")
			.WithTags("Links");

		group.MapResetVisits();

		RouteGroupBuilder linksGroup = group.MapGroup("/links");

		linksGroup.MapListLinks();
		linksGroup.MapCreateLink();
		linksGroup.MapGetLink();
		linksGroup.MapUpdateLink();
		linksGroup.MapDeleteLink();

		return group;
	}
}
