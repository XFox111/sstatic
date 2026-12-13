using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using SStatic.Auth.Configuration;

namespace SStatic.Auth;

/// <summary>
/// Web application builder extensions for adding and configuring authentication services.
/// </summary>
public static class BuilderExtensions
{
	/// <summary>
	/// Add authentication services.
	/// </summary>
	/// <param name="builder">Application builder.</param>
	/// <param name="appPrefix">A string that all API endpoints are prefixed with.</param>
	/// <exception cref="ArgumentException">If "Auth" section is missing from app's configuration.</exception>
	public static void AddAuthentication(this WebApplicationBuilder builder, string appPrefix)
	{
		AuthConfig authConfig = builder.Configuration.GetSection("Auth").Get<AuthConfig>()
			?? throw new ArgumentException("Authentication configuration is missing.");

		builder.Services.AddSingleton(authConfig);

		if (authConfig.Oidc is null && authConfig.Password is null)
			throw new ArgumentException("Either password or OIDC authentication must be configured.");

		if (authConfig.Oidc is not null)
		{
			if (string.IsNullOrEmpty(authConfig.Oidc.Configuration) ||
				string.IsNullOrEmpty(authConfig.Oidc.ClientId))
				throw new ArgumentException("OIDC configuration and client ID are required.");

			const string authenticationScheme = "DualAuthScheme";

			builder.Services.AddSingleton(authConfig.Oidc);
			builder.Services
				.AddAuthentication(authenticationScheme)
				.AddCookieScheme(appPrefix)
				.AddOpenIdScheme(authConfig.Oidc, appPrefix)
				.AddBearerScheme(authConfig.Oidc)
				.AddPolicyScheme(authenticationScheme, "Cookie or Bearer", options =>
					options.ForwardDefaultSelector = context =>
					{
						string? authorizationHeader = context.Request.Headers.Authorization.FirstOrDefault();

						return authorizationHeader?.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) is true
							? JwtBearerDefaults.AuthenticationScheme
							: CookieAuthenticationDefaults.AuthenticationScheme;
					}
				);
		}

		if (authConfig.Password is not null)
		{
			if (string.IsNullOrEmpty(authConfig.Password.Username))
				throw new ArgumentException("Password authentication username is required.");

			if (authConfig.Password.Password is not null && authConfig.Password.PasswordHash is not null)
				throw new ArgumentException("Configure either Password or PasswordHash, not both.");

			if (authConfig.Password.Password is null && authConfig.Password.PasswordHash is null)
				throw new ArgumentException("Password authentication requires either Password or PasswordHash.");

			builder.Services.AddSingleton(authConfig.Password);

			if (authConfig.Oidc is null)
				builder.Services
					.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
					.AddCookieScheme(appPrefix);
		}
	}

	private static AuthenticationBuilder AddCookieScheme(this AuthenticationBuilder builder, string apiPrefix) =>
		builder.AddCookie(options =>
		{
			static Task OnRedirectHandler(RedirectContext<CookieAuthenticationOptions> context)
			{
				context.Response.Headers.Location = context.RedirectUri;
				context.Response.StatusCode = StatusCodes.Status401Unauthorized;
				return Task.CompletedTask;
			}

			options.LoginPath = Utils.CombineSegments(apiPrefix, "/auth/login");
			options.ReturnUrlParameter = "redirect";
			options.SlidingExpiration = true;
			options.ExpireTimeSpan = TimeSpan.FromDays(30);

			options.Cookie.HttpOnly = true;
			options.Cookie.SameSite = SameSiteMode.Lax;
			options.Cookie.Name = "sstatic.auth";
			options.Cookie.IsEssential = true;

			options.Events.OnRedirectToLogin = OnRedirectHandler;
			options.Events.OnRedirectToAccessDenied = OnRedirectHandler;
			options.Events.OnSigningIn = context =>
			{
				if (context.Principal is null)
					return Task.CompletedTask;

				List<Claim> claims = [];

				if (context.Principal.FindFirst("sub") is Claim subClaim)
					claims.Add(subClaim);
				if (context.Principal.FindFirst("name") is Claim nameClaim)
					claims.Add(nameClaim);
				if (context.Principal.FindFirst("email") is Claim emailClaim)
					claims.Add(emailClaim);
				if (context.Principal.FindFirst("picture") is Claim pictureClaim)
					claims.Add(pictureClaim);

				foreach (ClaimsIdentity identity in context.Principal.Identities)
					foreach (Claim claim in identity.Claims.ToArray())
						identity.RemoveClaim(claim);

				foreach (Claim claim in claims)
					context.Principal.Identities.First().AddClaim(new(claim.Type, claim.Value));

				context.Response.StatusCode = StatusCodes.Status204NoContent;

				return Task.CompletedTask;
			};
		});

	private static AuthenticationBuilder AddBearerScheme(this AuthenticationBuilder builder, OidcConfig oidcConfig) =>
		builder.AddJwtBearer(options =>
		{
			options.MetadataAddress = oidcConfig.Configuration;
			options.Audience = oidcConfig.ClientId;
			options.TokenValidationParameters = new()
			{
				ValidateAudience = true,
				ValidateIssuer = true,
				ValidateIssuerSigningKey = true
			};
		});

	private static AuthenticationBuilder AddOpenIdScheme(
		this AuthenticationBuilder builder,
		OidcConfig oidcConfig,
		string apiPrefix
	) =>
		builder.AddOpenIdConnect(options =>
		{
			options.MetadataAddress = oidcConfig.Configuration;
			options.ClientId = oidcConfig.ClientId;
			options.ClientSecret = oidcConfig.ClientSecret;
			options.UsePkce = true;
			options.PushedAuthorizationBehavior = PushedAuthorizationBehavior.UseIfAvailable;

			options.CallbackPath = Utils.CombineSegments(apiPrefix, "/auth/oidc-signin");
			options.SignedOutCallbackPath = Utils.CombineSegments(apiPrefix, "/auth/oidc-logout");

			options.ResponseType = "code";
			options.GetClaimsFromUserInfoEndpoint = true;
			options.MapInboundClaims = false;

			options.Scope.Clear();
			options.Scope.Add("openid");
			options.Scope.Add("profile");
			options.Scope.Add("email");

			options.NonceCookie.Name = "sstatic.oidc-nonce.";
			options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
		});
}
