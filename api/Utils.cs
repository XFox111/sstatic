using System.Text;

namespace SStatic;

/// <summary>
/// Provides utility methods for the SStatic application.
/// </summary>
public static class Utils
{
	/// <summary>
	/// Combines multiple URI path segments.
	/// </summary>
	/// <param name="parts">URI path segments.</param>
	/// <returns>Combined URI path.</returns>
	public static string CombineSegments(params string[] parts)
	{
		StringBuilder sb = new();

		foreach (string part in parts)
		{
			string trimmed = part.Trim('/');

			if (!string.IsNullOrEmpty(trimmed))
				sb.Append('/').Append(trimmed);
		}

		if (sb.Length < 1)
			sb.Append('/');

		return sb.ToString();
	}

	/// <summary>
	/// Read password string from standard input, masking all input characters.
	/// </summary>
	/// <returns></returns>
	public static string ReadPassword()
	{
		StringBuilder sb = new();

		while (true)
		{
			ConsoleKeyInfo key = Console.ReadKey(intercept: true);

			if (key.Key is ConsoleKey.Enter)
				break;

			if (key.Key is ConsoleKey.Backspace)
			{
				if (sb.Length > 0)
				{
					sb.Remove(sb.Length - 1, 1);
					Console.Error.Write("\b \b");
				}
				continue;
			}

			if (key.Key is ConsoleKey.W or ConsoleKey.Backspace && key.Modifiers.HasFlag(ConsoleModifiers.Control))
			{
				Console.Error.Write(new string('\b', sb.Length) + new string(' ', sb.Length) + new string('\b', sb.Length));
				sb.Clear();
				continue;
			}

			sb.Append(key.KeyChar);
			Console.Error.Write("*");
		}

		Console.Error.WriteLine();
		return sb.ToString();
	}
}
