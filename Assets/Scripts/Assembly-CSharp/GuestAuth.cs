using System;
using System.Security.Cryptography;
using UnityEngine;

public static class GuestAuth
{
	private static string token;

	private static Uri serverUri;

	public static void Init()
	{
		serverUri = new Uri(SQSettings.SERVER_URL);
		string key = "authToken_" + serverUri.Authority;
		string saved = PlayerPrefs.GetString(key, string.Empty);
		if (saved.Length == 0)
		{
			byte[] bytes = new byte[32];
			using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(bytes);
			}
			saved = Convert.ToBase64String(bytes);

			PlayerPrefs.SetString(key, saved);
			PlayerPrefs.Save();
		}
		token = saved;
	}

	public static string AuthHeaderFor(Uri address)
	{
		if (token == null || Uri.Compare(address, serverUri, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return null;
		}
		return "Bearer " + token;
	}
}
