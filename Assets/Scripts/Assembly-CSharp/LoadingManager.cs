using System.Collections;
using System.Collections.Generic;
using MiniJSON;
using UnityEngine;
using UnityEngine.Networking;

public class LoadingManager : Singleton<LoadingManager>
{
	public delegate void OnFinishedDelegate();

	private static float lastYieldTime;

	private OnFinishedDelegate OnFinishedCallback;

	private List<IDataManager> LoadableList = new List<IDataManager>();

	public Dictionary<string, string> Databases = new Dictionary<string, string>();

	private void Start()
	{
		SQSettings.Init();

		//Fetch blueprints
		StartCoroutine(FetchBlueprintsCo());
	}

	IEnumerator FetchBlueprintsCo()
	{
		using (UnityWebRequest www = new UnityWebRequest(SQSettings.CDN_URL + "blueprints", "GET"))
		{
			www.downloadHandler = new DownloadHandlerBuffer();
			www.SetRequestHeader("Content-Type", "application/json");
			
			www.SendWebRequest();

			while (!www.isDone)
			{
				yield return null;
			}

			if (www.result != UnityWebRequest.Result.Success)
			{
				Debug.LogError("Blueprint download failed: " + www.url + " " + www.responseCode + " " + www.error);
				yield return StartCoroutine(ShowFetchFailedCo("Database was not fetched correctly, please restart the game."));
				yield break;
			}

			Debug.Log("Blueprint download complete. Response Code: " + www.responseCode + " Size: " + www.downloadHandler.data.Length);
			List<object> list = (List<object>)Json.Deserialize(www.downloadHandler.text);
			
			foreach (object item in list){
				Dictionary<string, object> dict = (Dictionary<string, object>)item;
				Databases.Add((string)dict["name"], (string)dict["data"]);
			}

			//sanity check
			//check if db_TownSchedule exists
			if (Databases.Count < 60 || !Databases.ContainsKey("db_TownSchedule"))
			{
				Debug.LogError("Blueprint sanity check failed");
				OnFinishedCallback = null;
				yield return StartCoroutine(ShowFetchFailedCo("Database was not fetched correctly"));
				yield break;
			}

			AddAllDataManagers();
		}
	}

	IEnumerator ShowFetchFailedCo(string body)
	{
		while (Singleton<SimplePopupController>.Instance == null)
		{
			yield return null;
		}
		Singleton<SimplePopupController>.Instance.ShowPrompt(KFFLocalization.Get("!!FAILED"), body, Application.Quit, null);
	}

	void AddAllDataManagers()
	{
		Add(TownScheduleDataManager.Instance);
		Add(SpeedUpDataManager.Instance);
		Add(ChatCountryBlacklistDataManager.Instance);
		Add(XPMaterialDataManager.Instance);
		Add(RandomDungeonFloorDataManager.Instance);
		Add(RandomDungeonRewardDataManager.Instance);
		Add(ExpeditionSlotCostDataManager.Instance);
		Add(CustomAIDataManager.Instance);
		Add(PlayerPortraitDataManager.Instance);
		Add(QuickChatDataManager.Instance);
		Add(PlayerTitleDataManager.Instance);
		Add(PlayerBadgeDataManager.Instance);
		Add(CardBackDataManager.Instance);
		Add(PvpRankDataManager.Instance);
		Add(LeagueDataManager.Instance);
		Add(TutorialBoardDataManager.Instance);
		Add(TutorialDataManager.Instance);
		Add(TutorialCardOverridesDataManager.Instance);
		Add(PlayerRankDataManager.Instance);
		Add(CurrencyPackageDataManager.Instance);
		Add(EvoMaterialDataManager.Instance);
		Add(XPTableDataManager.Instance);
		Add(CreatureStarRatingDataManager.Instance);
		Add(GameEventFXDataManager.Instance);
		Add(StatusDataManager.Instance);
		Add(CardDataManager.Instance);
		Add(LeaderVFXDataManager.Instance);
		Add(LeaderDataManager.Instance);
		Add(CreaturePassiveDataManager.Instance);
		Add(CreatureDataManager.Instance);
		Add(GachaWeightDataManager.Instance);
		Add(GachaSlotDataManager.Instance);
		Add(GachaEventDataManager.Instance);
		Add(SpecialSaleDataManager.Instance);
		Add(CalendarGiftDataManager.Instance);
		Add(MiscParams.Instance);
		Add(QuestLoadoutDataManager.Instance);
		Add(QuestDataManager.Instance);
		Add(TownBuildingDataManager.Instance);
		Add(KeyWordDataManager.Instance);
		Add(AchievementDataManager.Instance);
		Add(ScheduleDataManager.Instance);
		Add(DailyRouletteGiftDataManager.Instance);
		Add(InviteRewardsManager.Instance);
		Add(MailDataManager.Instance);
		Add(HelpDataManager.Instance);
		Add(TipsDataManager.Instance);
		Add(MissionDataManager.Instance);
		Add(NotificationDataManager.Instance);
		Add(VirtualGoodsDataManager.Instance);
		Add(PvpSeasonDataManager.Instance);
		Add(ExpeditionParams.Instance);
		Add(ExpeditionNameDataManager.Instance);
		Add(ExpeditionDifficultyDataManager.Instance);
		Add(ProfanityFilterDataManager.Instance);
		Add(EventTemplateDataManager.Instance);
		Add(EventBannersDataManager.Instance);
		Add(UpsightMilestoneManager.Instance);
	}

	public static bool ShouldYield()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool flag = realtimeSinceStartup - lastYieldTime > 0.03f;
		if (flag)
		{
			lastYieldTime = realtimeSinceStartup;
		}
		return flag;
	}

	public void Add(IDataManager item)
	{
		LoadableList.Add(item);
	}

	public void LoadAll(OnFinishedDelegate callback)
	{
		OnFinishedCallback = callback;
		StartCoroutine(LoadAllCo());
	}

	private IEnumerator LoadAllCo()
	{
		foreach (IDataManager ldr in LoadableList)
		{
			if (ldr != null)
			{
				Debug.Log("LoadingManager -- Loading " + ldr.ToString());
				yield return StartCoroutine(ldr.Load());
			}
		}
		if (OnFinishedCallback != null)
		{
			OnFinishedCallback();
		}
	}

	public void UnloadAll()
	{
		foreach (IDataManager loadable in LoadableList)
		{
			if (loadable != null)
			{
				loadable.Unload();
			}
		}
	}
}
