using System;
using UnityEngine;

public class FacebookPoster
{
	private const string WALL_POST_URL = "http://www.facebook.com/dialog/feed";

	private const string APP_ID = "400888542511490";

	private const string PAGE_LINK = "http://www.facebook.com";

	public static void PrefillAndShow(string title, string caption, string body)
	{
		string url = WALL_POST_URL + "?app_id=" + APP_ID + "&link=" + PAGE_LINK + "&name=" + Uri.EscapeDataString(title) + "&caption=" + Uri.EscapeDataString(caption) + "&description=" + Uri.EscapeDataString(body) + "&redirect_uri=http://www.facebook.com";
		Application.OpenURL(url);
	}
}