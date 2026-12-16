using System.Collections;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Video;

public class MoviePlayer : MonoBehaviour
{
	public VideoClip[] Videos;

	public VideoPlayer videoPlayer;

	private void Start(){
		# if UNITY_EDITOR || UNITY_WEBGL
			DetachedSingleton<SceneFlowManager>.Instance.LoadVersionCheckSceneDirect();
		# endif
		videoPlayer.loopPointReached += UpdateVideoPlayer;
	}

	public void UpdateVideoPlayer(UnityEngine.Video.VideoPlayer vp){
		if (vp.clip == Videos[0]){
			vp.clip = Videos[1];
			vp.Play();
		}
		else{
			vp.Stop();
			DetachedSingleton<SceneFlowManager>.Instance.LoadVersionCheckSceneDirect();
		}
	}

	void Update(){
		if (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || Input.anyKeyDown){
			UpdateVideoPlayer(videoPlayer);
		}
	}
}
