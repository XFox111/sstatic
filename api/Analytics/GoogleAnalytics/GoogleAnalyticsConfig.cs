namespace SStatic.Analytics.GoogleAnalytics;

/// <summary>
/// Configuration for Google Analytics 4.
/// </summary>
public class GoogleAnalyticsConfig
{
	/// <summary>
	/// Google Analytics 4 measurement ID.
	/// </summary>
	/// <example>G-XXXXXXXXXX</example>
	public string MeasurementId { get; set; } = null!;

	/// <summary>
	/// Measurement Protocol API secret.
	/// </summary>
	public string ApiSecret { get; set; } = null!;

	/// <summary>
	/// HTTP endpoint for Google Analytics Measurement Protocol.
	/// </summary>
	/// <value><c>https://www.google-analytics.com/mp/collect</c> (default)</value>
	public string Endpoint { get; set; } = "https://www.google-analytics.com/mp/collect";
}
