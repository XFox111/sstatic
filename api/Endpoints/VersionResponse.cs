namespace SStatic.Endpoints;

/// <summary>
/// A response model containing version information.
/// </summary>
/// <param name="Version">Version number of the current build.</param>
/// <param name="Commit">Git SHA256 commit hash from which the app was built.</param>
/// <param name="Date">ISO-8601 UTC date when the build was created.</param>
public record VersionResponse(
	string Version,
	string Commit,
	string Date
);
