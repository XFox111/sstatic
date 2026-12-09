using System.ComponentModel;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Routing;

namespace SStatic.Auth.Endpoints;

public static partial class AuthEndpoints
{
	private static IEndpointConventionBuilder MapLoginEndpoint(this IEndpointRouteBuilder builder) =>
		builder.MapGet("/login", (
			[Description("The redirect URI after login.")] string? redirect,
			LinkGenerator linkGenerator
		) =>
		{
			if (!RedirectHttpResult.IsLocalUrl(redirect))
				redirect = linkGenerator.GetPathByName("GetUserInfo");

			return Results.Challenge(new()
			{
				RedirectUri = redirect
			}, [OpenIdConnectDefaults.AuthenticationScheme]);
		})
			.WithName("Login")
			.WithSummary("Login")
			.WithDescription("Initiate the login process. See OpenID specification for more details.")
			.ShortCircuit();
}
