using System.ComponentModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SStatic.Auth.Configuration;
using SStatic.OpenApi;

namespace SStatic.Auth.Endpoints;

public static partial class AuthEndpoints
{
	private static RouteHandlerBuilder MapPasswordLoginEndpoint(this IEndpointRouteBuilder builder) =>
		builder.MapPost("/login", (
			[Description("Login request body")] LoginRequest request,
			[FromServices] PasswordConfig? authConfig = default
		) =>
		{
			if (authConfig is null)
				return Results.Problem("Endpoint unavailable.", statusCode: StatusCodes.Status403Forbidden);

			bool failed = false;

			if (!authConfig.Username.Equals(request.Username, StringComparison.OrdinalIgnoreCase))
				failed = true;

			if (authConfig.Password is not null)
				failed |= !authConfig.Password.Equals(request.Password);
			else if (authConfig.PasswordHash is not null)
			{
				PasswordHasher<object> hasher = new();
				failed |= hasher.VerifyHashedPassword(null!, authConfig.PasswordHash, request.Password)
					== PasswordVerificationResult.Failed;
			}

			if (failed)
				return Results.Problem("Incorrect username or password.", statusCode: StatusCodes.Status401Unauthorized);

			Claim[] claims = [
				new Claim(ClaimTypes.NameIdentifier, authConfig.Username)
			];

			ClaimsIdentity claimsIdentity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme);
			ClaimsPrincipal principal = new(claimsIdentity);

			return Results.SignIn(principal);
		})
			.RequireRateLimiting("PasswordLogin")
			.WithName("PasswordLogin")
			.WithSummary("Log in using password")
			.WithDescription("""
			Authenticate user using login/password pair.
			Only cookie-base authentication is available for this method.
			This endpoint is available only if administrator has enabled it.
			""")
			.WithProblem(StatusCodes.Status401Unauthorized, "Incorrect username or password.")
			.WithProblem(StatusCodes.Status403Forbidden, "Password authentication is not available.")
			.WithProblem(StatusCodes.Status429TooManyRequests, "Rate limit exceeded.")
			.WithStatusCode(StatusCodes.Status204NoContent, "User successfully logged in.");
}

/// <summary>
/// Password login request body.
/// </summary>
/// <example>
/// {
///     "username": "user",
///     "password": "qwerty123"
/// }
/// </example>
/// <param name="Username">Username.</param>
/// <param name="Password">Plaintext password.</param>
public record LoginRequest(
	string Username,
	string Password
);
