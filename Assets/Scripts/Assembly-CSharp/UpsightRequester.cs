using UnityEngine;

public class UpsightRequester
{
	public static void RequestContent(string requestId)
	{
		Debug.Log("Upsight: RequestContent");
		requestId = UpsightMilestoneManager.Instance.GetRequestIDWithCondition(requestId);
		Upsight.recordMilestoneEvent(requestId);
	}
}
