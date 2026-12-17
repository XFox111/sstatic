using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using SStatic.Analytics.Services;
using UAParser;

namespace SStatic.Analytics.GoogleAnalytics;

/// <summary>
/// Event reporting service for Google Analytics 4.
/// </summary>
public class GoogleAnalyticsProvider(
	GoogleAnalyticsConfig config,
	ILogger<GoogleAnalyticsProvider> logger,
	Parser uaParser,
	GeoIpService geoService
) : IAnalyticsProvider
{
	/// <inheritdoc />
	public async Task SendReportAsync(VisitReport report, CancellationToken? token)
	{
		try
		{
			logger.LogDebug(
				"Logging {url} visit to Google Analytics endpoint ({endpoint})",
				report.VisitedUrl, config.Endpoint
			);

			UriBuilder endpoint = new(config.Endpoint);
			endpoint.Query = QueryString.FromUriComponent(endpoint.Query)
				.Add("measurement_id", config.MeasurementId)
				.Add("api_secret", config.ApiSecret)
				.ToUriComponent();

			using HttpRequestMessage request = new(HttpMethod.Post, endpoint.Uri);
			Dictionary<string, object> parameters = new(StringComparer.Ordinal)
			{
				["page_location"] = report.VisitedUrl,
				["language"] = report.Language ?? "unknown",
				["dead_link"] = report.IsDeadLink
			};

			if (report.Referer is not null)
				parameters["page_referrer"] = report.Referer;

			foreach (string tag in report.Tags)
				parameters[tag] = true;

			foreach (KeyValuePair<string, string> utmTag in report.UtmData)
				parameters[utmTag.Key] = utmTag.Value;

			ClientInfo agentInfo = uaParser.Parse(report.UserAgent);

			GoogleAnalyticsRequest payload = new(
				ClientId: GetClientId(report.IpAddress, report.UserAgent),
				Device: CreateDeviceInfo(agentInfo, report.Language),
				UserLocation: CreateUserLocation(geoService.GetRecord(report.IpAddress)),
				// ValidationBehavior: "ENFORCE_RECOMMENDATIONS",
				Events:
				[
					new GoogleAnalyticsEvent(
						Name: "page_view",
						Parameters: parameters
					)
				]
			);

			request.Content = JsonContent.Create(payload, new MediaTypeHeaderValue("application/json"));

			using HttpClient httpClient = new();
			using HttpResponseMessage response = await httpClient.SendAsync(
				request,
				token ?? CancellationToken.None
			);
			response.EnsureSuccessStatusCode();
		}
		catch (Exception ex)
		{
			logger.LogError(exception: ex, message: "Failed to send Google Analytics event.");
		}
	}

	private static string GetClientId(string ipAddress, string userAgent)
	{
		byte[] hash = SHA256.HashData(
			Encoding.UTF8.GetBytes($"{ipAddress}|{userAgent}"));

		uint first = BitConverter.ToUInt32(hash, 0) & 0x7FFFFFFF;
		uint second = BitConverter.ToUInt32(hash, 4) & 0x7FFFFFFF;

		return $"{first + 1}.{second + 1}";
	}

	private static GoogleAnalyticsDevice CreateDeviceInfo(ClientInfo agentInfo, string? language)
	{
		string deviceFamily = agentInfo.Device.Family;
		bool isTablet = deviceFamily.StartsWith("iPad", StringComparison.OrdinalIgnoreCase)
			|| deviceFamily.Contains("tablet", StringComparison.OrdinalIgnoreCase);
		bool isMobile = !deviceFamily.Equals("Other", StringComparison.OrdinalIgnoreCase)
			|| agentInfo.OS.Family.Equals("Android", StringComparison.OrdinalIgnoreCase)
			|| agentInfo.OS.Family.Equals("iOS", StringComparison.OrdinalIgnoreCase);
		string category = isTablet
			? "tablet"
			: isMobile ? "mobile" : "desktop";

		return new GoogleAnalyticsDevice(
			Category: category,
			Language: language,
			OperatingSystem: EmptyToNull(agentInfo.OS.Family),
			OperatingSystemVersion: FormatVersion(agentInfo.OS.Major, agentInfo.OS.Minor, agentInfo.OS.Patch),
			Model: EmptyToNull(agentInfo.Device.Model) ?? "Unknown",
			Brand: EmptyToNull(agentInfo.Device.Brand),
			Browser: EmptyToNull(agentInfo.UA.Family),
			BrowserVersion: FormatVersion(agentInfo.UA.Major, agentInfo.UA.Minor, agentInfo.UA.Patch)
		);
	}

	private static GoogleAnalyticsUserLocation? CreateUserLocation(GeoIpInfo? geoInfo)
	{
		if (geoInfo is null)
			return null;

		string? city = EmptyToNull(geoInfo.City);
		string? countryId = EmptyToNull(geoInfo.CountryCode);

		return city is null && countryId is null
			? null
			: new GoogleAnalyticsUserLocation(City: city, CountryId: countryId);
	}

	private static string? FormatVersion(params string[] parts)
	{
		string version = string.Join('.', parts.Where(part => !string.IsNullOrEmpty(part)));
		return EmptyToNull(version);
	}

	private static string? EmptyToNull(string? value) =>
		string.IsNullOrWhiteSpace(value) || value.Equals("Other", StringComparison.OrdinalIgnoreCase)
			? null
			: value;

	private record GoogleAnalyticsRequest(
		[property: JsonPropertyName("client_id")]
		string ClientId,

		[property: JsonPropertyName("device")]
		GoogleAnalyticsDevice? Device,

		[property: JsonPropertyName("user_location"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		GoogleAnalyticsUserLocation? UserLocation,

		[property: JsonPropertyName("events")]
		GoogleAnalyticsEvent[] Events,

		[property: JsonPropertyName("validation_behavior"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? ValidationBehavior = null
	);

	private record GoogleAnalyticsDevice(
		[property: JsonPropertyName("category")]
		string Category,

		[property: JsonPropertyName("language"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? Language,

		[property: JsonPropertyName("operating_system"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? OperatingSystem,

		[property: JsonPropertyName("operating_system_version"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? OperatingSystemVersion,

		[property: JsonPropertyName("model"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? Model,

		[property: JsonPropertyName("brand"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? Brand,

		[property: JsonPropertyName("browser"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? Browser,

		[property: JsonPropertyName("browser_version"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? BrowserVersion
	);

	private record GoogleAnalyticsUserLocation(
		[property: JsonPropertyName("city"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? City,

		[property: JsonPropertyName("country_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		string? CountryId
	);

	private record GoogleAnalyticsEvent(
		[property: JsonPropertyName("name")]
		string Name,

		[property: JsonPropertyName("params")]
		Dictionary<string, object> Parameters
	);
}
