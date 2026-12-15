using Multiplayer;
using UnityEngine;

public class PvPLeaderboardListEntry : UIStreamingGridListItem
{
	public UILabel Name;

	public UILabel Placement;

	public UILabel Score;

	public string PlayerCode;

	public override void Populate(object dataObj)
	{
		LeaderboardData leaderboardData = dataObj as LeaderboardData;
		Name.text = leaderboardData.name;
		Placement.text = leaderboardData.rank + ".";
		Score.text = leaderboardData.trophies.ToString();
		PlayerCode = leaderboardData.playerid;
	}

	public void Update()
	{
		if (PlayerCode == Singleton<PlayerInfoScript>.Instance.GetPlayerCode())
		{
			Name.color = Color.yellow;
			Placement.color = Color.yellow;
			Score.color = Color.yellow;
		}
		else
		{
			Name.color = Color.white;
			Placement.color = Color.white;
			Score.color = Color.white;
		}
	}
}
