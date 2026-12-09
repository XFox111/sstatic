using System.Diagnostics;
using System.Text.RegularExpressions;

namespace SStatic.Services;

/// <summary>
/// A hosted service that manages the React development server for the SPA during development.
/// </summary>
public partial class SpaDevelopmentServer(
	IHostEnvironment environment,
	ILogger<SpaDevelopmentServer> logger,
	AppConfig appConfig
) : IHostedService, IDisposable
{
	private Process? _process;
	private bool _serverStarted;

	/// <inheritdoc/>
	public async Task StartAsync(CancellationToken cancellationToken)
	{
		if (!environment.IsDevelopment())
			logger.LogWarning(
				"SPA development server is intended to work in development mode only. Current environment: {EnvironmentName}",
				environment.EnvironmentName
			);

		string appPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "..", "app"));

		if (!Directory.Exists(appPath))
			throw new DirectoryNotFoundException($"The React app directory was not found at '{appPath}'.");

		string appPrefix = ('/' + appConfig.Prefix.Trim('/')).TrimEnd('/') + '/';

		ProcessStartInfo startInfo = new()
		{
			FileName = "npm",
			WorkingDirectory = appPath,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true,
			Arguments = $"run dev -- --base={appPrefix} --port 5173 --strictPort"
		};

		Process process = new() { StartInfo = startInfo };

		if (!process.Start())
			throw new InvalidOperationException("Failed to start the React development server.");

		_process = process;
		process.OutputDataReceived += (_, eventArgs) =>
		{
			if (eventArgs.Data is not null)
			{
				logger.LogDebug("[Vite] {Output}", eventArgs.Data);

				if (VitePortRegex.IsMatch(eventArgs.Data))
					_serverStarted = true;
			}
		};
		process.ErrorDataReceived += (_, eventArgs) =>
		{
			if (eventArgs.Data is not null)
				logger.LogDebug("[Vite] [stderr] {Output}", eventArgs.Data);
		};
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();

		try
		{
			DateTime deadline = DateTime.UtcNow.AddSeconds(30);

			while (DateTime.UtcNow < deadline)
			{
				cancellationToken.ThrowIfCancellationRequested();

				if (process.HasExited)
				{
					throw new InvalidOperationException(
						$"The React development server exited with code {process.ExitCode}. Use LogLevel = Debug for more information."
					);
				}

				if (_serverStarted)
				{
					logger.LogInformation("React development server is ready at port 5173");
					return;
				}
			}

			throw new TimeoutException("Timed out waiting for the React development server to start.");
		}
		catch
		{
			await StopProcessAsync(cancellationToken);
			throw;
		}
	}

	/// <inheritdoc/>
	public Task StopAsync(CancellationToken cancellationToken) =>
		StopProcessAsync(cancellationToken);

	/// <inheritdoc/>
	public void Dispose()
	{
		GC.SuppressFinalize(this);
		StopProcessAsync().Wait();
	}

	private async Task StopProcessAsync(CancellationToken cancellationToken = default)
	{
		Process? process = _process;
		_process = null;

		if (process is null)
			return;

		if (!process.HasExited)
		{
			process.Kill(entireProcessTree: true);
			await process.WaitForExitAsync(cancellationToken);
		}

		process.Dispose();
	}

	[GeneratedRegex(@"Local:\s+http://localhost:(\d+)")]
	private static partial Regex VitePortRegex { get; }
}
