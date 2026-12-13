using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using SStatic;
using SStatic.Analytics;
using SStatic.Auth;
using SStatic.Endpoints;
using SStatic.Middleware;
using SStatic.OpenApi;
using SStatic.Services;
using SStatic.Shortener;
using SStatic.Shortener.Middleware;
using SStatic.StaticFiles;
using SStatic.StaticFiles.Middleware;
using IPNetwork = System.Net.IPNetwork;

if (args.FirstOrDefault()?.Equals("hash-password") ?? false)
{
	CreatePasswordHash();
	return;
}

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddIniFile("config.ini", optional: true, reloadOnChange: false);

// Get main configuration
AppConfig appConfig = builder.Configuration.GetSection("App").Get<AppConfig>() ?? new();

if (args.FirstOrDefault()?.Equals("get-root") ?? false)
{
	Console.WriteLine(appConfig.DataRoot);
	return;
}

appConfig.EnableOpenApi ??= builder.Environment.IsDevelopment();
builder.Services.AddSingleton(appConfig);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.ConfigureHttpJsonOptions(options =>
	options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower))
);

// Configure database connection
builder.Services.AddDbContext<DatabaseContext>(options =>
{
	options.UseSqlite(appConfig.SqliteConnectionString);
	options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
});

// Configure basic services
builder.Services
	.AddValidation()
	.AddProblemDetails()
	.AddHealthChecks();

// Configure OpenAPI
if (appConfig.EnableOpenApi is true)
	builder.Services
		.AddOpenApi(options =>
			options.AddTransformers()
		);

// Configure key services
builder.Services
	.AddShortenerServices(appConfig.DataRoot, builder.Configuration.GetSection("App:Shortener"))
	.AddStaticFilesServices(appConfig.DataRoot, builder.Configuration.GetSection("App:Files"))
	.AddAnalytics(builder.Configuration.GetSection("Analytics"));

// Configure authentication
builder.Services.AddAuthorization();
builder.AddAuthentication(appConfig.Prefix);
builder.Services.AddRateLimiter(options =>
{
	options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
	options.AddPolicy("PasswordLogin", context =>
		RateLimitPartition.GetFixedWindowLimiter(
			context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
			_ => new FixedWindowRateLimiterOptions
			{
				PermitLimit = 5,
				Window = TimeSpan.FromMinutes(1),
				QueueLimit = 0
			}));
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
	options.ForwardedHeaders = ForwardedHeaders.All;

	if (appConfig.AllowedProxies.Length < 1)
		options.KnownIPNetworks.Add(IPNetwork.Parse("127.0.0.0/8"));
	else
		foreach (string cidr in appConfig.AllowedProxies)
			if (IPNetwork.TryParse(cidr, out IPNetwork network))
				options.KnownIPNetworks.Add(network);
});

#if DEBUG
builder.Services.AddHostedService<SpaDevelopmentServer>();
#endif

WebApplication app = builder.Build();

// Perform database migration, if needed
using (IServiceScope scope = app.Services.CreateScope())
{
	DatabaseContext context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
	context.Database.Migrate();
}

app.UseForwardedHeaders();
app.UseRouting();

// Use this middleware only if request was resolved to an endpoint
app.UseWhen(context => context.GetEndpoint()?.RequestDelegate is not null, appBuilder =>
{
	appBuilder.UseStatusCodePages();
	appBuilder.UseRateLimiter();
	appBuilder.UseAuthentication();
	appBuilder.UseAuthorization();
});

app.UseWithHost(appConfig.Host, appBuilder =>
	SpaMiddleware.UseSpaStaticFiles(appBuilder, appConfig.Prefix)
);

app.UseSharedStaticFiles();
app.UseShortener();

app.UseWithHost(appConfig.Host, appBuilder =>
	appBuilder.UseSpaIndexFallback(appConfig.Prefix)
);

app.MapAppEndpoints(appConfig.Prefix, mapOpenApi: appConfig.EnableOpenApi.Value)
	.RequireHost(appConfig.Host);

app.MapGet("/robots.txt", (
	IWebHostEnvironment env,
	[FromKeyedServices("files")] PhysicalFileProvider? fileProvider = null
) =>
{
	IFileInfo? robotsFile = fileProvider?.GetFileInfo("robots.txt");

	if (robotsFile?.Exists is not true)
		robotsFile = env.WebRootFileProvider.GetFileInfo("robots.txt");

	return robotsFile.Exists
		? Results.File(robotsFile.PhysicalPath!, "text/plain")
		: Results.NotFound();
})
	.ShortCircuit()
	.ExcludeFromDescription();

app.ScheduleLinksCleanup();

app.Run();

void CreatePasswordHash()
{
	string password = args.Length > 1 ? args[1] : string.Empty;

	if (string.IsNullOrEmpty(password))
	{
		Console.Error.Write("Enter password: ");
		password = Utils.ReadPassword();

		if (string.IsNullOrEmpty(password))
		{
			Console.Error.WriteLine("No password was provided.");
			return;
		}

		Console.Error.Write("Repeat password: ");
		if (password != Utils.ReadPassword())
		{
			Console.Error.WriteLine("Passwords don't match.");
			return;
		}
	}

	PasswordHasher<object> hasher = new();
	Console.Write(hasher.HashPassword(null!, password));
	Console.Error.WriteLine();
}
