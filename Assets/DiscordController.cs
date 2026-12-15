using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_STANDALONE_LINUX
using Discord;
#endif

public class DiscordController : MonoBehaviour
{
	#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_STANDALONE_LINUX
	private static DiscordController _instance;
	public static DiscordController Instance
	{
		get
		{
			return _instance;
		}
	}

	public Discord.Discord discord;

	const int timeBetweenRPCs = 15;

	float timer = 10;

	void Start () 
	{
		_instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		discord = new Discord.Discord(1195791006017269870, (System.UInt64)Discord.CreateFlags.NoRequireDiscord);
		Discord.Activity activity = new Discord.Activity
		{
			State = "Loading...",
		};
		UpdateRPC(activity);
	}

	public void UpdateRPC(Discord.Activity newactivity)
	{
		ActivityManager activityManager = discord.GetActivityManager();
		//set icon
		newactivity.Assets.LargeImage = "app_icon";

		
		if (Singleton<PlayerInfoScript>.Instance.IsInitialized)
		{
			//set small image to leader
			Loadout currentLoadout = Singleton<PlayerInfoScript>.Instance.GetCurrentLoadout();
			currentLoadout.Leader.Form.ParseKeywords();
			if (!string.IsNullOrEmpty(currentLoadout.Leader.SelectedSkin.PortraitTexture))
			{
				newactivity.Assets.SmallImage = currentLoadout.Leader.SelectedSkin.PortraitTexture.Replace("UI/FTUEBundle/Icons_Leaders/", string.Empty).ToLower();
			}
			else
			{
				newactivity.Assets.SmallImage = null;
			}

			//set small image text to leader name
			if (!string.IsNullOrEmpty(currentLoadout.Leader.Form.Name))
			{
				newactivity.Assets.SmallText = currentLoadout.Leader.Form.Name;
			}
			else
			{
				newactivity.Assets.SmallText = null;
			}

			//set large image text to multiplayer name
			string mpname = Singleton<PlayerInfoScript>.Instance.GetPlayerName();
			if (!string.IsNullOrEmpty(mpname))
			{
				newactivity.Assets.LargeText = mpname;
			}
			else
			{
				newactivity.Assets.LargeText = null;
			}
		}

		activityManager.UpdateActivity(newactivity, (res) =>
		{
			if (res == Discord.Result.Ok)
			{
				Debug.Log("DISCORD: Successfully updated Discord RPC: " + newactivity.State);
			}
			else
			{
				Debug.LogError("Failed to update Discord RPC, result: " + res.ToString());
			}
		});
	}

	void Update ()
	{
		if (discord == null) return;
		discord.RunCallbacks();

		timer -= Time.deltaTime;

		if (timer <= 0)
		{
			timer = timeBetweenRPCs;

			//check currently loaded scenes

			Scene[] scenes = SceneManager.GetAllScenes();
			Discord.Activity activity = new Discord.Activity();
			foreach (Scene scene in scenes)
			{
				if (scene.name == "FrontEndScene")
				{
					activity.State = "In Town";
					UpdateRPC(activity);
					return;
				}
				else if (scene.name == "BattleScene")
				{
					activity.State = "In Battle";
					//check if in multiplayer
					if (Singleton<PlayerInfoScript>.Instance.IsInitialized)
					{
						if (Singleton<PlayerInfoScript>.Instance.StateData.MultiplayerMode)
						{
							activity.State = "In battle (PVP)";
							//show opponent name
							if (!string.IsNullOrEmpty(Singleton<PlayerInfoScript>.Instance.PvPData.OpponentName))
							{
								activity.Details = "Against " + Singleton<PlayerInfoScript>.Instance.PvPData.OpponentName;
							}
							else
							{
								activity.Details = null;
							}

						}
						else
						{
							//show battle name
						}
					}
					UpdateRPC(activity);
				}
			}
		}
	}
	#endif
}