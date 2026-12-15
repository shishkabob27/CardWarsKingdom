using System.Net.Http.Headers;
using System.Net;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using VideoKit;
using System.Data;

public class EveryplayController : MonoBehaviour
{
	public string Metadata;

	private static EveryplayController _instance;

	private VideoKitRecorder videoKitRecorder;

	private uint recordingTimeStamp;
	

	public static EveryplayController Instance
	{
		get
		{
			return _instance;
		}
	}

	public uint VideoTimeStamp
	{
		get
		{
			return recordingTimeStamp;
		}
	}

	private void Start()
	{
		_instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		videoKitRecorder = GetComponent<VideoKitRecorder>();
		videoKitRecorder.frameRate = 30;
		videoKitRecorder.videoBitRate = 3000000;
		DeleteAllRecordings();
	}

	public bool StartRecording()
	{
		Debug.Log("Attempting to start recording");

		//check if everyplay is disabled
		if (Singleton<PlayerInfoScript>.Instance.SaveData.EveryPlayEnabled == false)
		{
			Debug.LogWarning("Everyplay is disabled");
			return false;
		}

		if (videoKitRecorder.status == VideoKitRecorder.Status.Recording)
		{
			Debug.LogWarning("Already recording");
			return true;
		}

		//cap fps to 30
		Application.targetFrameRate = 30;

		videoKitRecorder.StartRecording();

		Debug.Log("Recording started");

		return true;
	}

	public bool StopRecording()
	{
		Debug.Log("Attempting to stop recording");
		if (videoKitRecorder.status != VideoKitRecorder.Status.Recording)
		{
			Debug.LogWarning("Already stopped");
			return true;
		}

		videoKitRecorder.StopRecording();

		//uncap fps unless on mobile, then set to 60
		Application.targetFrameRate = -1;
		if (Application.isMobilePlatform) Application.targetFrameRate = 60;

		Metadata = Singleton<PlayerInfoScript>.Instance.PvPData.OpponentID + "_" + recordingTimeStamp;

		return true;
	}

	public string GetLastFilepath()
	{
		FileInfo[] files = new DirectoryInfo(Path.Combine(Application.persistentDataPath, "recordings")).GetFiles("*.mp4");

		if (files.Length == 0)
		{
			return null;
		}

		FileInfo latest = files[0];
		foreach (FileInfo file in files)
		{
			if (file.LastWriteTime > latest.LastWriteTime)
			{
				latest = file;
			}
		}
		return latest.FullName;
	}

	public bool ExportLastRecording()
	{
		return true;
	}

	public void DeleteAllRecordings(){
		try
		{
			FileInfo[] files = new DirectoryInfo(Path.Combine(Application.persistentDataPath, "recordings")).GetFiles("*.mp4");

			foreach (FileInfo file in files)
			{
				File.Delete(file.FullName);
			}
		}
		catch (Exception e)
		{
			Debug.LogError("Failed to delete recordings: " + e);
		}
	}

	public string GetVideoId()
	{
		recordingTimeStamp = UnityExtensions.UnixTimestamp(DateTime.UtcNow);
		return Singleton<PlayerInfoScript>.Instance.PvPData.OpponentID + "_" + recordingTimeStamp;
	}
}