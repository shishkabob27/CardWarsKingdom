using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeStage.AntiCheat.Detectors;
using System;

public class ACTkManager : MonoBehaviour
{
	// Start is called before the first frame update
	void Start()
	{
		ObscuredCheatingDetector.StartDetection(ObscuredCheat);
		InjectionDetector.StartDetection(InjectionCheat);
	}

	void ObscuredCheat()
	{
		OnDetection("obscured");
	}

	void InjectionCheat()
	{
		OnDetection("injection");
	}

	private void OnDetection(string message)
	{
		//send upsight
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		try
		{
			dictionary.Add("type", message);
			
			if(Singleton<PlayerInfoScript>.Instance.IsInitialized)
			{
				if (DetachedSingleton<SceneFlowManager>.Instance.InFrontEnd())
				{	
					dictionary.Add("hard_currency", Singleton<PlayerInfoScript>.Instance.SaveData.HardCurrency);
					dictionary.Add("soft_currency", Singleton<PlayerInfoScript>.Instance.SaveData.SoftCurrency);
					dictionary.Add("pvp_currency", Singleton<PlayerInfoScript>.Instance.SaveData.PvPCurrency);
					dictionary.Add("inventory_space", Singleton<PlayerInfoScript>.Instance.SaveData.FilledInventoryCount + "/" + Singleton<PlayerInfoScript>.Instance.SaveData.InventorySpace);
					int currentStamina;
					int maxStamina;
					int secondsUntilNextStamina;
					DetachedSingleton<StaminaManager>.Instance.GetStaminaInfo(StaminaType.Quests, out currentStamina, out maxStamina, out secondsUntilNextStamina);
					dictionary.Add("stamina", currentStamina + "/" + maxStamina);
				}
				else if (DetachedSingleton<SceneFlowManager>.Instance.InBattleScene())
				{
					dictionary.Add("pvp", Singleton<PlayerInfoScript>.Instance.StateData.MultiplayerMode.ToString());
					dictionary.Add("game_state", Singleton<DWGame>.Instance.GetCurrentGameState().ToString());
					dictionary.Add("battle_duration", Singleton<DWGame>.Instance.battleDuration.ToString());
					dictionary.Add("turn_number", Singleton<DWGame>.Instance.turnNumber.ToString());
					dictionary.Add("turn_duration", Singleton<DWGame>.Instance.turnDuration.ToString());
					dictionary.Add("turn_actions", string.Join(",", Singleton<DWGame>.Instance.turnActions));
					dictionary.Add("battle_started", Singleton<DWGame>.Instance.battleStarted.ToString());

					if (Singleton<PlayerInfoScript>.Instance.StateData.MultiplayerMode)
					{
						dictionary.Add("match_id", Singleton<PlayerInfoScript>.Instance.PvPData.MatchId);
						dictionary.Add("opponent_id", Singleton<PlayerInfoScript>.Instance.PvPData.OpponentID);
						dictionary.Add("opponent_name", Singleton<PlayerInfoScript>.Instance.PvPData.OpponentName);
						dictionary.Add("ranked", Singleton<PlayerInfoScript>.Instance.PvPData.RankedMode);
						dictionary.Add("match_duration", Singleton<DWGame>.Instance.MultiplayerSecondsLeft.ToString());
						dictionary.Add("action_points", Singleton<DWGame>.Instance.CurrentBoardState.GetPlayerState(PlayerType.User).ActionPoints.ToString());
					}
				}

				dictionary.Add("platform", Application.platform.ToString());
			}            
		}
		catch (Exception)
		{
			throw;
		}

		try
		{
			Singleton<KFFUpsightVGController>.Instance.RecordCustomEvent("detector", dictionary);
		}
		catch (Exception)
		{
			throw;
		}
	}
}
