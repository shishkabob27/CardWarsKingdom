using System;
using System.Collections;
using System.Collections.Generic;
using Multiplayer;
using UnityEngine;

public class TownSettingsController : Singleton<TownSettingsController>
{
	public enum OptionTypeKPI
	{
		Music,
		SFX,
		CameraTilt,
		Replays,
		Language
	}

	public UITweenController ShowTween;

	public UITweenController HideTween;

	public UITweenController ShowMenuTween;

	public UITweenController HideMenuTween;

	public UILabel PlayerName;

	public UILabel PlayerID;

	public UILabel ButtonConnectLabel;

	public GameObject PrivacyPolicyButton;

	public UIGrid ButtonsParent;

	public GameObject FaqButton;

	public GameObject DragonStonesButton;

	public GameObject SctlButton;

	public GameObject SettlementsButton;

	public GameObject FacebookButton;

	public UITexture LeaderTex;

	public UILabel versionLbl;

	public UIPopupList langList;

	public PopupListLocalizationKeys langListPopupKeys;

	public UILabel langLbl;

	private string mLeaderName;

	private bool mAudioInitialized;

	private float mMusicVol;

	private float mSoundVol;

	private bool mTiltCam;

	private bool mReplays;

	public static List<string> langeSettingList = new List<string> { "ENGLISH", "SPANISH", "FRENCH", "ITALIAN", "JAPANESE", "KOREAN", "PORTUGUESE", "RUSSIAN", "TURKISH" };

	public UIToggle AccountViewToggle;

	public UIToggle OptionsToggle;

	public UIToggle HelpToggle;

	public GameObject[] TogglePanels;

	private UIToggle mCurrentToggle;

	public GameObject MusicButtonOn;

	public GameObject MusicButtonOff;

	public GameObject SoundButtonOn;

	public GameObject SoundButtonOff;

	public GameObject TiltCamButtonOn;

	public GameObject TiltCamButtonOff;

	public GameObject ReplaysButtonOn;

	public GameObject ReplaysButtonOff;

	private bool isTabInitialized;

	public bool Privacy = true;

	public bool Custom;

	private string LinkPrivacy = "http://www.cartoonnetwork.com/legal/priv_tou.html#textBox_priv_a";

	private string LinkTerms = "http://www.cartoonnetwork.com/legal/priv_tou.html#textBox_priv_a";

	public string LinkCustom;

	public static ResponseFlag CodeRedeemFlag { get; set; }

	private void Start()
	{
		showVersionNumber();
		langListPopupKeys.LocalizedKeys = new List<string>();
		for (int i = 0; i < langeSettingList.Count; i++)
		{
			langListPopupKeys.LocalizedKeys.Add("!!" + langeSettingList[i]);
		}
		UpdateLangListPosition();
	}

	public void OnClickTransfer()
	{
		Singleton<SimplePopupController>.Instance.ShowPrompt("Link Device", "Play this account on another device too. Get a code here, then enter it on the other device. Your account and save stay on this device.", delegate
		{
			StartCoroutine(GetTransferCodeCo());
		}, delegate
		{
			StartCoroutine(EnterTransferCodeCo());
		}, "Get Code", "Enter Code");
	}

	private IEnumerator GetTransferCodeCo()
	{
		Dictionary<string, object> result = null;
		Singleton<BusyIconPanelController>.Instance.Show();
		// The other device loads whatever the server has, so get the latest save there first.
		bool? saved = null;
		Singleton<PlayerInfoScript>.Instance.Save(delegate(bool success)
		{
			saved = success;
		});
		while (!saved.HasValue)
		{
			yield return null;
		}
		if (saved.Value)
		{
			SessionManager.Instance.theSession.Server.GetTransferCode((data, status) => result = data);
			while (result == null)
			{
				yield return null;
			}
		}
		Singleton<BusyIconPanelController>.Instance.Hide();
		if (result == null || !result.ContainsKey("code"))
		{
			Singleton<SimplePopupController>.Instance.ShowMessage(string.Empty, KFFLocalization.Get("!!SERVER_ERROR_MESSAGE"), true);
			yield break;
		}
		Singleton<SimplePopupController>.Instance.ShowMessage((string)result["code"], "Enter this code on your other device within 15 minutes. Your save stays on this device too. Don't share the code: anyone who enters it can play on this account.");
	}

	private IEnumerator EnterTransferCodeCo()
	{
		SimplePopupController popup = Singleton<SimplePopupController>.Instance;
		bool? confirmed = null;
		yield return null;
		popup.ShowInput("Enter Code", delegate
		{
			confirmed = true;
		}, delegate
		{
			confirmed = false;
		});
		while (!confirmed.HasValue)
		{
			yield return null;
		}
		string code = popup.GetInputValue();
		if (!confirmed.Value || code.Length == 0)
		{
			yield break;
		}
		confirmed = null;
		popup.ShowPrompt(string.Empty, "This device will switch to the other account. You won't be able to get back to the account that's on it now, unless another device also has it.", delegate
		{
			confirmed = true;
		}, delegate
		{
			confirmed = false;
		}, "Switch", "Cancel");
		while (!confirmed.HasValue)
		{
			yield return null;
		}
		if (!confirmed.Value)
		{
			yield break;
		}
		Dictionary<string, object> result = null;
		Singleton<BusyIconPanelController>.Instance.Show();
		Session session = SessionManager.Instance.theSession;
		session.Server.RedeemTransferCode(code, (data, status) => result = data);
		while (result == null)
		{
			yield return null;
		}
		Singleton<BusyIconPanelController>.Instance.Hide();
		if (session.Server.IsNetworkError(result))
		{
			popup.ShowMessage(string.Empty, KFFLocalization.Get("!!SERVER_ERROR_MESSAGE"), true);
		}
		else if (!(bool)result["success"])
		{
			popup.ShowMessage(string.Empty, "That code is wrong or has expired.", true);
		}
		else
		{
			Singleton<ChatManager>.Instance.EndChat();
			session.ReloadGame();
		}
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	public void Show()
	{
		ShowTween.Play();
		if (FaqButton != null)
		{
			FaqButton.SetActive(true);
		}
		if (DragonStonesButton != null)
		{
			DragonStonesButton.SetActive(false);
		}
		if (SctlButton != null)
		{
			SctlButton.SetActive(false);
		}
		if (SettlementsButton != null)
		{
			SettlementsButton.SetActive(false);
		}
		if (ButtonsParent != null)
		{
			ButtonsParent.Reposition();
		}
		Singleton<HelpScreenController>.Instance.Populate();
		mTiltCam = Singleton<PlayerInfoScript>.Instance.SaveData.TownTiltCam;
		mReplays = Singleton<PlayerInfoScript>.Instance.SaveData.EveryPlayEnabled;
		mMusicVol = Singleton<SLOTAudioManager>.Instance.musicVolume;
		mSoundVol = Singleton<SLOTAudioManager>.Instance.soundVolume;
		if (mTiltCam)
		{
			ToggleTiltCamOn();
		}
		else
		{
			ToggleTiltCamOff();
		}
		if (mReplays)
		{
			ToggleReplaysOn();
		}
		else
		{
			ToggleReplaysOff();
		}
		if (mMusicVol > 0f)
		{
			ToggleMusicOn();
		}
		else
		{
			ToggleMusicOff();
		}
		if (mSoundVol > 0f)
		{
			ToggleSoundOn();
		}
		else
		{
			ToggleSoundOff();
		}
		UpdatePanelState();
	}

	public void OnClickClose()
	{
		if (mTiltCam != Singleton<PlayerInfoScript>.Instance.SaveData.TownTiltCam || mMusicVol != Singleton<SLOTAudioManager>.Instance.musicVolume || mSoundVol != Singleton<SLOTAudioManager>.Instance.soundVolume)
		{
			Singleton<PlayerInfoScript>.Instance.Save();
		}
		HideTween.Play();
	}

	public void OnClickMenuClose()
	{
		HideMenuTween.Play();
	}

	private void Update()
	{
		if (!mAudioInitialized && Singleton<SLOTAudioManager>.Instance.IsInitialized())
		{
			float musicVolume = Singleton<SLOTAudioManager>.Instance.musicVolume;
			float soundVolume = Singleton<SLOTAudioManager>.Instance.soundVolume;
			if (musicVolume > 0f)
			{
				ToggleMusicOn();
			}
			else
			{
				ToggleMusicOff();
			}
			if (soundVolume > 0f)
			{
				ToggleSoundOn();
			}
			else
			{
				ToggleSoundOff();
			}
			mAudioInitialized = true;
		}
		if (Singleton<PlayerInfoScript>.Instance.IsInitialized)
		{
			Loadout currentLoadout = Singleton<PlayerInfoScript>.Instance.GetCurrentLoadout();
			currentLoadout.Leader.Form.ParseKeywords();
			if (string.IsNullOrEmpty(mLeaderName) || mLeaderName != currentLoadout.Leader.SelectedSkin.Name)
			{
				Singleton<SLOTResourceManager>.Instance.QueueUITextureLoad(currentLoadout.Leader.SelectedSkin.PortraitTexture, "FTUEBundle", "UI/UI/LoadingPlaceholder", LeaderTex);
				mLeaderName = currentLoadout.Leader.Form.Name;
			}
		}
	}

	private void UpdatePanelState()
	{
		PlayerInfoScript instance = Singleton<PlayerInfoScript>.Instance;
		PlayerID.text = instance.GetFormattedPlayerCode();
		PlayerName.text = instance.GetPlayerName();
	}

	public void OnClickCustomize()
	{
		Singleton<PlayerCustomizationController>.Instance.ShowDefault();
	}

	public void OnClickUnblockPlayers()
	{
		Singleton<SimplePopupController>.Instance.ShowPrompt(string.Empty, KFFLocalization.Get("!!CLEAR_IGNORE_LIST_PROMPT"), ConfirmUnblock, null);
	}

	private void ConfirmUnblock()
	{
		Singleton<PlayerInfoScript>.Instance.SaveData.IgnoredPlayers.Clear();
		Singleton<PlayerInfoScript>.Instance.Save();
	}

	public void SwitchTab()
	{
		if (!isTabInitialized)
		{
			isTabInitialized = true;
			mCurrentToggle = UIToggle.GetActiveToggle(AccountViewToggle.group);
			for (int i = 0; i < TogglePanels.Length; i++)
			{
				TogglePanels[i].SetActive(i == mCurrentToggle.toggleId);
			}
		}
		ShowMenuTween.Play();
	}

	public void OnSoundVolumeChange()
	{
		Singleton<SLOTAudioManager>.Instance.SetSoundVolumeMasterAudio();
	}

	public void OnMusicVolumeChange()
	{
		Singleton<SLOTAudioManager>.Instance.SetMusicVolumeMasterAudio();
	}

	public void ToggleSoundOn()
	{
		Singleton<SLOTAudioManager>.Instance.SetSoundVolumeMasterAudio(1f);
		SoundButtonOff.SetActive(true);
		SoundButtonOn.SetActive(false);
		KPIOption(OptionTypeKPI.SFX, "On");
	}

	public void ToggleSoundOff()
	{
		Singleton<SLOTAudioManager>.Instance.SetSoundVolumeMasterAudio(0f);
		SoundButtonOff.SetActive(false);
		SoundButtonOn.SetActive(true);
		KPIOption(OptionTypeKPI.SFX, "Off");
	}

	public void ToggleMusicOn()
	{
		Singleton<SLOTAudioManager>.Instance.SetMusicVolumeMasterAudio(1f);
		MusicButtonOff.SetActive(true);
		MusicButtonOn.SetActive(false);
		KPIOption(OptionTypeKPI.Music, "On");
	}

	public void ToggleMusicOff()
	{
		Singleton<SLOTAudioManager>.Instance.SetMusicVolumeMasterAudio(0f);
		MusicButtonOff.SetActive(false);
		MusicButtonOn.SetActive(true);
		KPIOption(OptionTypeKPI.Music, "Off");
	}

	public void ToggleTiltCamOn()
	{
		Singleton<MouseOrbitCamera>.Instance.EnableTiltCam(true);
		TiltCamButtonOn.SetActive(false);
		TiltCamButtonOff.SetActive(true);
		KPIOption(OptionTypeKPI.CameraTilt, "On");
		PlayerPrefs.SetInt("EnableTiltCam", 1);
	}

	public void ToggleTiltCamOff()
	{
		Singleton<MouseOrbitCamera>.Instance.EnableTiltCam(false);
		TiltCamButtonOff.SetActive(false);
		TiltCamButtonOn.SetActive(true);
		KPIOption(OptionTypeKPI.CameraTilt, "Off");
		PlayerPrefs.SetInt("EnableTiltCam", 0);
	}

	public void ToggleReplaysOn()
	{
		ReplaysButtonOn.SetActive(false);
		ReplaysButtonOff.SetActive(true);
		KPIOption(OptionTypeKPI.Replays, "On");
		Singleton<PlayerInfoScript>.Instance.SaveData.EveryPlayEnabled = true;
		Singleton<PlayerInfoScript>.Instance.Save();
	}

	public void ToggleReplaysOff()
	{
		ReplaysButtonOff.SetActive(false);
		ReplaysButtonOn.SetActive(true);
		KPIOption(OptionTypeKPI.Replays, "Off");
		Singleton<PlayerInfoScript>.Instance.SaveData.EveryPlayEnabled = false;
		Singleton<PlayerInfoScript>.Instance.Save();
	}

	private string GetLinkPrivacy()
	{
		return LinkPrivacy;
	}

	private string GetLinkTerms()
	{
		return LinkTerms;
	}

	public void OpenUrl()
	{
		if (testInternetConnection())
		{
			if (Privacy)
			{
				string text = KFFLocalization.Get("!!PRIVACY_LINK");
				if (!string.IsNullOrEmpty(text))
				{
					text = LinkPrivacy;
				}
				Application.OpenURL(text);
			}
			else if (Custom)
			{
				Application.OpenURL(LinkCustom);
			}
		}
		else
		{
			Singleton<SimplePopupController>.Instance.ShowMessage(string.Empty, KFFLocalization.Get("!!CONNECTIONFAILED"));
		}
	}

	//Copy User ID
	public void OpenPrivacyPolicy()
	{
		GUIUtility.systemCopyBuffer = SessionManager.Instance.theSession.ThePlayer.playerId;
		Singleton<SimplePopupController>.Instance.ShowMessage(string.Empty, "User ID copied to clipboard.");
	}

	//Delete save
	public void OpenTermsOfUse()
	{
		//Prompt user for confirmation
		Singleton<SimplePopupController>.Instance.ShowPrompt(string.Empty, "Are you sure you want to delete your save?", ConfirmDeleteSave, null);
	}

	public void ConfirmDeleteSave()
	{
		SessionManager.Instance.theSession.WebFileServer.DeleteETagFile();
		SessionManager.Instance.theSession.ReloadGame();
	}

	public static bool testInternetConnection()
	{
		bool flag = false;
		if (Application.internetReachability != NetworkReachability.ReachableViaCarrierDataNetwork && Application.internetReachability != NetworkReachability.ReachableViaLocalAreaNetwork)
		{
			return false;
		}
		return true;
	}

	private void showInternetAlert()
	{
	}

	public void OnClickDragonStonesButton()
	{
		PlayerSaveData saveData = Singleton<PlayerInfoScript>.Instance.SaveData;
		string body = string.Format(KFFLocalization.Get("!!DRAGON_STONES_INFO_POPUP"), saveData.HardCurrency.ToString(), saveData.PaidHardCurrency.ToString(), saveData.FreeHardCurrency.ToString());
		Singleton<SimplePopupController>.Instance.ShowMessage(string.Empty, body);
	}

	public void OnClickSCTLButton()
	{
		if (testInternetConnection())
		{
			Application.OpenURL("http://www.cartoonnetwork.com/legal/priv_tou.html#textBox_priv_a");
		}
		else
		{
			Singleton<SimplePopupController>.Instance.ShowMessage(string.Empty, KFFLocalization.Get("!!CONNECTIONFAILED"));
		}
	}

	public void OnClickSettlementsButton()
	{
		if (testInternetConnection())
		{
			Application.OpenURL("http://www.cartoonnetwork.com/legal/priv_tou.html#textBox_priv_a");
		}
		else
		{
			Singleton<SimplePopupController>.Instance.ShowMessage(string.Empty, KFFLocalization.Get("!!CONNECTIONFAILED"));
		}
	}

	public void showVersionNumber()
	{
		string isdev = "";
		#if DEVELOPMENT_BUILD || UNITY_EDITOR
		isdev = "dev";
		#endif
		if (versionLbl != null)
		{
			versionLbl.text = SQSettings.SERVER_PREFIX + " v." + Application.version + " " + isdev;
		}
	}

	public void changeLangSetting()
	{
		try
		{
			string value = langeSettingList[getLangSettingListIndex()];
			SystemLanguage systemLanguage = (SystemLanguage)(int)Enum.Parse(typeof(SystemLanguage), value, true);
			LanguageCode languageCode = Language.LanguageNameToCode(systemLanguage);
			if (languageCode != Language.CurrentLanguage())
			{
				Singleton<PlayerInfoScript>.Instance.SaveData.selectedLang = languageCode;
				PlayerPrefs.SetString("M2H_lastLanguage", languageCode.ToString());
				Language.SwitchLanguage(languageCode);
				KPIOption(OptionTypeKPI.Language, languageCode.ToString());
				langList.Close();
				SessionManager.Instance.theSession.ReloadGame();
			}
		}
		catch
		{
		}
	}

	private int getLangSettingListIndex()
	{
		for (int i = 0; i < langList.items.Count; i++)
		{
			if (langList.items[i].Equals(langList.value))
			{
				return i;
			}
		}
		return 0;
	}

	private void KPIOption(OptionTypeKPI option, string value)
	{
		string upsightEvent = "Option." + option.ToString() + "." + value;
		Singleton<KFFUpsightVGController>.Instance.RecordCustomEvent(upsightEvent);
	}

	public void UpdateLangListPosition()
	{
		string text = Language.LanguageCodeToName(Language.CurrentLanguage()).ToString();
		for (int i = 0; i < langeSettingList.Count; i++)
		{
			if (text.ToUpper().Equals(langeSettingList[i]))
			{
				langList.value = langList.items[i];
				langLbl.text = KFFLocalization.Get("!!" + langeSettingList[i]);
				langList.UpdatetextLabelToSelection(langLbl);
			}
		}
	}
}
