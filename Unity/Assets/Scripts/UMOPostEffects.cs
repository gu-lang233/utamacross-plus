using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// UMO: Live 场景近裁剪 0.3，把深度精度提高约 3 倍，减少远景 Z-fighting。
// AR 场景跳过；离开 Live 场景时相机随场景销毁，这里只在相机还活着时做一次还原。
public class UMOPostEffects : MonoBehaviour
{
	private const float NearClip = 0.3f;
	private const float CheckInterval = 1.0f;

	private static UMOPostEffects s_instance;
	private float m_nextCheck;
	private string m_appliedScene;
	private readonly List<Camera> m_touched = new List<Camera>();
	private readonly List<float> m_original = new List<float>();

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void UMO_Create()
	{
		if(s_instance != null)
			return;
		GameObject go = new GameObject("UMOPostEffects");
		Object.DontDestroyOnLoad(go);
		s_instance = go.AddComponent<UMOPostEffects>();
	}

	private void Update()
	{
		float now = Time.realtimeSinceStartup;
		if(now < m_nextCheck)
			return;
		m_nextCheck = now + CheckInterval;

		RuntimeSettings settings = RuntimeSettings.CurrentSettings;
		string sceneName = SceneManager.GetActiveScene().name;
		bool live = !string.IsNullOrEmpty(sceneName) && sceneName != "AR" && (sceneName == "RhythmGame" || sceneName == "RhythmGameSkip");

		if(settings == null || !settings.HighNearClip || !live)
		{
			if(m_appliedScene != null)
			{
				RestoreAll();
				m_appliedScene = null;
			}
			return;
		}

		if(m_appliedScene != sceneName)
		{
			m_touched.Clear();
			m_original.Clear();
			m_appliedScene = sceneName;
		}

		int applied = 0;
		Camera[] cams = Camera.allCameras;
		bool hasMain = false;
		for(int i = 0; i < cams.Length; i++)
		{
			Camera c = cams[i];
			if(c != null && c.CompareTag("MainCamera"))
			{
				hasMain = true;
				break;
			}
		}
		for(int i = 0; i < cams.Length; i++)
		{
			Camera c = cams[i];
			if(c == null || c.orthographic)
				continue;
			bool isMain = c.CompareTag("MainCamera");
			if(!isMain && (hasMain || (c.cullingMask & 1) == 0))
				continue;
			if(c.nearClipPlane <= 0f || c.nearClipPlane >= NearClip)
				continue;
			if(m_touched.Contains(c))
				continue;
			m_touched.Add(c);
			m_original.Add(c.nearClipPlane);
			c.nearClipPlane = NearClip;
			applied++;
		}
		if(applied > 0)
			Debug.Log("[UMO] Live near clip " + NearClip.ToString("F1") + " applied to " + applied + " camera(s)");
	}

	private void RestoreAll()
	{
		for(int i = 0; i < m_touched.Count; i++)
		{
			Camera c = m_touched[i];
			if(c != null)
				c.nearClipPlane = m_original[i];
		}
		m_touched.Clear();
		m_original.Clear();
	}

	private void OnDestroy()
	{
		RestoreAll();
		if(s_instance == this)
			s_instance = null;
	}
}
