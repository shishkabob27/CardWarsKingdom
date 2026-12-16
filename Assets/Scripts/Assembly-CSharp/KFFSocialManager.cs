#define ASSERTS_ON
using System;
using System.Collections.Generic;
using UnityEngine;

public class KFFSocialManager : Singleton<KFFSocialManager>
{
	public enum APIStatus
	{
		FAIL_INITIALIZATION = 1,
		INITIALIZED = 2,
		LOGGEDIN = 4,
		FAILED_LOGIN = 8,
		PROFILE_AQUIRED = 0x10,
		AVATAR_AQUIRED = 0x20
	}

	public class FB_Profile
	{
		public Texture2D Avatar;

		public string Name;

		public string UserId;

		public List<object> Friends;

		public List<object> InvitableFriends;

		public List<object> InvitedFriends;
	}

	public enum AchievementIDs
	{
		DW_NEWGAME,
		DW_LVL_2,
		DW_LVL_10,
		DW_LVL_30,
		DW_LVL_50,
		DW_ALL_HEROS,
		DW_QUEST_5,
		DW_QUEST_10,
		DW_QUEST_50,
		DW_EARN_GEM_100,
		DW_BATTLES_4,
		DW_BATTLES_10,
		DW_BATTLES_20,
		DW_BATTLES_40,
		DW_BATTLES_100
	}

	private FB_Profile User = new FB_Profile();

	public static APIStatus Status_FB = APIStatus.FAIL_INITIALIZATION;

	private ISocialGamingNetworkListener Listener;

	public FB_Profile FBUser
	{
		get
		{
			return User;
		}
	}

	public static event Action<List<object>> FB_InviteResultEvent;

	// The Facebook SDK is gone, so nobody is ever logged in: FriendList, which the scenes still use, gets nothing to show or send.
	public void FB_SendInvite()
	{
	}

	public void FB_SendInvite(List<string> playerIds)
	{
	}

	public List<object> FB_GetInvitedFriendList()
	{
		return null;
	}

	public List<object> FB_GetInvitableFriendList()
	{
		return null;
	}

	private void Start()
	{
		//Listener = new KFFGooglePlusListener();
		if (Listener != null)
		{
			Listener.OnEnable();
		}
	}

	private void OnDisable()
	{
		if (Listener != null)
		{
			Listener.OnDisable();
		}
	}

	public bool IsAuthenticated()
	{
		if (Listener == null)
		{
			return false;
		}
		return Listener.IsAuthenticated();
	}

	public void ReportAchievement(AchievementIDs aID, int aStep = 1)
	{
		if (Listener == null)
		{
			return;
		}
		List<AchievementData> database = AchievementDataManager.Instance.GetDatabase();
		string text = aID.ToString();
		foreach (AchievementData item in database)
		{
			if (item.ID == text)
			{
				Listener.ReportAchievement(item.Android_ID, aStep);
			}
		}
	}

	public void ShowAchievements()
	{
		if (Listener != null)
		{
			Listener.ShowAchievements();
		}
	}

	public void ShowBannerAchievement()
	{
		if (Listener != null)
		{
			Listener.ShowBannerAchievement();
		}
	}
}