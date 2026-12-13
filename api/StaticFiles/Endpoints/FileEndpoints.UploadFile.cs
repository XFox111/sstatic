using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;
using SStatic.OpenApi;
using SStatic.StaticFiles.Configuration;
using SStatic.StaticFiles.Services;

namespace SStatic.StaticFiles.Endpoints;

/// <summary>
/// A collection of endpoints for managing files and directories.
/// </summary>
public static partial class FileEndpoints
{
	private static RouteHandlerBuilder MapUploadFile(this IEndpointRouteBuilder builder) =>
		builder.MapPut("/{**path=/}", async (
			[Description("The path of the directory to upload the file to.")] string path,
			HttpContext context,
			FilesConfig config,
			FileInfoProvider fileInfoProvider
		) =>
		{
			string dirPath = fileInfoProvider.GetFullPath(path);

			if (!Directory.Exists(dirPath))
				return Results.Problem($"Directory '{path}' not found.",
					statusCode: StatusCodes.Status404NotFound);

			if (
				!MediaTypeHeaderValue.TryParse(context.Request.ContentType, out MediaTypeHeaderValue? contentType) ||
				contentType is null ||
				!contentType.MediaType.Equals("multipart/form-data", StringComparison.OrdinalIgnoreCase)
			)
				return Results.Problem("A multipart/form-data request is required.",
					statusCode: StatusCodes.Status400BadRequest);

			string boundary = HeaderUtilities.RemoveQuotes(contentType.Boundary).Value ?? string.Empty;

			if (string.IsNullOrWhiteSpace(boundary))
				return Results.Problem("The multipart request is missing its boundary.",
					statusCode: StatusCodes.Status400BadRequest);

			MultipartReader reader = new(boundary, context.Request.Body);
			MultipartSection? section;

			if (config.MaxFileUploadSize > 0 && context.Request.ContentLength > config.MaxFileUploadSize)
				return Results.Problem($"File size exceeds {config.MaxFileUploadSize} bytes",
					statusCode: StatusCodes.Status413PayloadTooLarge);

			try
			{
				while ((section = await reader.ReadNextSectionAsync(context.RequestAborted)) is not null)
				{
					if (
						!ContentDispositionHeaderValue.TryParse(section.ContentDisposition, out ContentDispositionHeaderValue? disposition) ||
						disposition is null ||
						!disposition.DispositionType.Equals("form-data", StringComparison.OrdinalIgnoreCase) ||
						!string.Equals(HeaderUtilities.RemoveQuotes(disposition.Name).Value, "file", StringComparison.Ordinal)
					)
						return Results.Problem("The multipart request is invalid.",
							statusCode: StatusCodes.Status400BadRequest);

					StringSegment submittedFileName = disposition.FileNameStar.HasValue
						? disposition.FileNameStar
						: disposition.FileName;
					string? fileName = HeaderUtilities.RemoveQuotes(submittedFileName).Value;

					if (string.IsNullOrWhiteSpace(fileName) || fileName is "." or "..")
						return Results.Problem("The multipart request does not contain a file name.",
							statusCode: StatusCodes.Status400BadRequest);

					fileName = Path.GetFileName(fileName.Replace('\\', '/'));

					if (string.IsNullOrWhiteSpace(fileName))
						return Results.Problem("The multipart request contains an invalid file name.",
							statusCode: StatusCodes.Status400BadRequest);

					string filePath = Path.Combine(dirPath, fileName);
					string temporaryFilePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".upload");

					try
					{
						long totalBytes = 0;
						byte[] buffer = new byte[64 * 1024];

						await using (FileStream stream = new(
							temporaryFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
							buffer.Length, FileOptions.Asynchronous | FileOptions.SequentialScan))
						{
							int bytesRead;
							while ((bytesRead = await section.Body.ReadAsync(buffer, context.RequestAborted)) > 0)
							{
								if (
									config.MaxFileUploadSize > 0 &&
									totalBytes > config.MaxFileUploadSize - (long)bytesRead
								)
									return Results.Problem($"File size exceeds {config.MaxFileUploadSize} bytes",
										statusCode: StatusCodes.Status413PayloadTooLarge);

								totalBytes += bytesRead;
								await stream.WriteAsync(buffer.AsMemory(0, bytesRead), context.RequestAborted);
							}
						}

						File.Move(temporaryFilePath, filePath, overwrite: true);

						FileDetails fileInfo = fileInfoProvider.GetFileDetails(filePath);
						return Results.CreatedAtRoute(
							"GetFileInfo", new RouteValueDictionary() { ["path"] = fileInfo.Path }, fileInfo);
					}
					finally
					{
						if (File.Exists(temporaryFilePath))
							File.Delete(temporaryFilePath);
					}
				}
			}
			catch (InvalidDataException)
			{
				return Results.Problem("The multipart request is invalid.",
					statusCode: StatusCodes.Status400BadRequest);
			}

			return Results.Problem("The multipart request does not contain a file.",
				statusCode: StatusCodes.Status400BadRequest);
		})
			.DisableAntiforgery()
			.WithMetadata(new RequestSizeLimitAttribute(long.MaxValue))
			.Accepts<IFormFile>("multipart/form-data")
			.WithName("UploadFile")
			.WithSummary("Upload a file")
			.WithDescription("Upload a file to the specified directory. If file already exists, it will be overwritten.")
			.WithStatusCode<FileDetails>(StatusCodes.Status201Created, "File uploaded successfully.")
			.WithProblem(StatusCodes.Status404NotFound, "Directory not found.")
			.WithProblem(StatusCodes.Status400BadRequest, "The request is invalid.")
			.WithProblem(StatusCodes.Status413PayloadTooLarge, "File size exceeds maximum allowed size.");
}
