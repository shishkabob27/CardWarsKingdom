using System.Net.Http.Headers;
using System.Net;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Data;

public class EveryplayController : MonoBehaviour
{
	public string Metadata;

	private static EveryplayController _instance;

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
	}

	public bool StartRecording()
	{
		return false;
	}

	public bool StopRecording()
	{
		return true;
	}

	public string GetLastFilepath()
	{
		return null;
	}

	public bool ExportLastRecording()
	{
		return true;
	}

	public void DeleteAllRecordings(){
	}

	public string GetVideoId()
	{
		recordingTimeStamp = UnityExtensions.UnixTimestamp(DateTime.UtcNow);
		return Singleton<PlayerInfoScript>.Instance.PvPData.OpponentID + "_" + recordingTimeStamp;
	}
}