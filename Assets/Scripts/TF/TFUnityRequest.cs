#if UNITY_WEBGL
using System;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Networking;

// Stands in for TFWebClient in browsers, where System.Net can't open connections.
public static class TFUnityRequest
{
	private const int TIMEOUT_SECONDS = 30;

	// status is 0 when no response arrived: offline, timed out, or refused by the browser (CORS)
	public delegate void CompleteHandler(HttpStatusCode status, byte[] data, WebHeaderCollection headers);

	public static bool IsSuccess(HttpStatusCode status)
	{
		return (int)status >= 200 && (int)status < 300;
	}

	public static void Send(string url, string method, byte[] body, WebHeaderCollection headers, CompleteHandler callback)
	{
		UnityWebRequest request = new UnityWebRequest(new Uri(url), method);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.timeout = TIMEOUT_SECONDS;
		if (body != null && body.Length > 0)
		{
			request.uploadHandler = new UploadHandlerRaw(body);
		}
		foreach (string header in headers)
		{
			SetHeader(request, header, headers[header]);
		}
		SetHeader(request, "version", Application.version);
		SetHeader(request, "platform", Application.platform.ToString());
		if (PlayerInfoScript.Instance != null)
		{
			SetHeader(request, "player-id", PlayerInfoScript.Instance.GetPlayerCode());
		}
		SetHeader(request, "Authorization", GuestAuth.AuthHeaderFor(request.uri));
		request.SendWebRequest().completed += delegate
		{
			HttpStatusCode status = 0;
			byte[] data;
			WebHeaderCollection responseHeaders = new WebHeaderCollection();
			using (request)
			{
				bool gotResponse = request.result == UnityWebRequest.Result.Success || request.result == UnityWebRequest.Result.ProtocolError;
				if (gotResponse)
				{
					status = (HttpStatusCode)request.responseCode;
				}
				if (!IsSuccess(status))
				{
					Debug.LogWarning(method + " " + url + " failed: " + request.responseCode + " " + request.error);
				}
				data = request.downloadHandler.data ?? new byte[0];
				Dictionary<string, string> received = request.GetResponseHeaders();
				if (received != null)
				{
					foreach (KeyValuePair<string, string> header in received)
					{
						responseHeaders[header.Key] = header.Value;
					}
				}
			}
			callback(status, data, responseHeaders);
		};
	}

	private static void SetHeader(UnityWebRequest request, string name, string value)
	{
		// UnityWebRequest throws on empty values
		if (!string.IsNullOrEmpty(value))
		{
			request.SetRequestHeader(name, value);
		}
	}
}
#endif
