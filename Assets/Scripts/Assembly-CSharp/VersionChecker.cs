using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using MiniJSON;
using UnityEngine;
using UnityEngine.Networking;

public class VersionChecker : Singleton<VersionChecker>
{
	public float TimeBetweenChecks;

	private bool mChecking;

	private float mCheckTimer = -1f;

	private long currentServerVersion = -1;

	private void Update()
	{
		if (!Singleton<TownEnvironmentHolder>.Instance.Loaded || !Singleton<TownController>.Instance.IsIntroDone() || mChecking)
		{
			return;
		}
		if (mCheckTimer <= 0f)
		{
			if (!Singleton<MouseOrbitCamera>.Instance.IsZoomedInToBuilding())
			{
				CheckVersion();
			}
		}
		else
		{
			mCheckTimer -= Time.deltaTime;
		}
	}

	public void CheckVersion(Action callbackWhenUpToDate = null)
	{
		StartCoroutine(CheckVersionCo(callbackWhenUpToDate));
	}

	private IEnumerator CheckVersionCo(Action callbackWhenUpToDate)
	{
		mChecking = true;
		Singleton<BusyIconPanelController>.Instance.Show();
		int result = -1;
		Dictionary<string, object> data = null;

		using (UnityWebRequest www = new UnityWebRequest(SQSettings.MANIFEST_URL, "GET"))
		{
			www.downloadHandler = new DownloadHandlerBuffer();
			www.SetRequestHeader("Content-Type", "application/json");
			
			www.SendWebRequest();

			while (!www.isDone)
			{
				yield return null;
			}

			if (www.result == UnityWebRequest.Result.Success)
			{
				data = (Dictionary<string, object>)Json.Deserialize(www.downloadHandler.text);
				result = 1;
			}
			else
			{
				result = 0;
			}
		}
		Singleton<BusyIconPanelController>.Instance.Hide();
		if (result == 0 || data == null || !data.ContainsKey("version"))
		{
			OnError(callbackWhenUpToDate);
			yield break;
		}
		long newServerVersion = (long)data["version"];

		if (currentServerVersion == -1)
		{
			currentServerVersion = newServerVersion;
		}

		if (newServerVersion > currentServerVersion)
		{
			Debug.Log("Server has a new version!");
			Singleton<SimplePopupController>.Instance.ShowMessage(string.Empty, KFFLocalization.Get("!!NEW_GAME_DATA"), RestartGame);
			yield break;
		}
		mCheckTimer = TimeBetweenChecks;
		mChecking = false;
		if (callbackWhenUpToDate != null)
		{
			callbackWhenUpToDate();
		}
	}

	private void OnError(Action callbackWhenUpToDate)
	{
		Singleton<SimplePopupController>.Instance.ShowMessage(string.Empty, KFFLocalization.Get("!!SERVER_ERROR_MESSAGE"), delegate
		{
			CheckVersion(callbackWhenUpToDate);
		});
	}

	private void RestartGame()
	{
		Singleton<ChatManager>.Instance.EndChat();
		SessionManager.Instance.theSession.ReloadGame();
	}
}
