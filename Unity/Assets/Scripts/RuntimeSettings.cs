
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.SmartFormat;

[CreateAssetMenu(fileName = "RuntimeSettings", menuName = "ScriptableObjects/RuntimeSettings", order = 1)]
class RuntimeSettings : ScriptableObject
{
#if UNITY_EDITOR
	[MenuItem("UMO/Options", priority=2)]
	static void ShowOption()
	{
		PopUpAssetInspector.Create(CurrentSettings);
	}
#endif

	private static RuntimeSettings m_currentSettings;
	public static RuntimeSettings CurrentSettings
	{
		get
		{
			if (m_currentSettings == null)
			{
				m_currentSettings = Resources.Load<RuntimeSettings>("EditorRuntimeSettings");
				if (m_currentSettings == null)
					m_currentSettings = new RuntimeSettings();
				
				UMO_PlayerPrefs.CheckLoad();
				m_currentSettings.CanSkipUnplayedSongs = UMO_PlayerPrefs.GetInt("CanSkipSongs", 1) == 1;
				m_currentSettings.DisableMaxVopFastCompletionLimit = UMO_PlayerPrefs.GetInt("DisableMaxVopFastCompletionLimit", 0) == 1;
				m_currentSettings.DisableHeadRotation = UMO_PlayerPrefs.GetInt("DisableHeadRotation", 0) == 1;
				m_currentSettings.IsInvincibleCheat = UMO_PlayerPrefs.GetInt("InvincibleMode", 0) == 1;
				m_currentSettings.ForcePerfectNote = UMO_PlayerPrefs.GetInt("ForcePerfect", 0) == 1;
				m_currentSettings.DisableNoteSound = UMO_PlayerPrefs.GetInt("DisableNoteSound", 1) == 1;
				m_currentSettings.DisableWatermark = UMO_PlayerPrefs.GetInt("DisableWatermark", 1) == 1;
				m_currentSettings.MinigameAutoPlay = UMO_PlayerPrefs.GetInt("MinigameAutoPlay", 0) == 1;
				m_currentSettings.DisplayIdInName = UMO_PlayerPrefs.GetInt("DisplayIdInName", 0) == 1;
				m_currentSettings.EnableInfoLog = UMO_PlayerPrefs.GetInt("EnableInfoLog", 0) == 1;
				m_currentSettings.EnableErrorLog = UMO_PlayerPrefs.GetInt("EnableErrorLog", 0) == 1;
				m_currentSettings.DisableCrywareLowLatency = UMO_PlayerPrefs.GetInt("DisableCrywareLowLatency", 0) == 1;
				m_currentSettings.UseTouchScreen = UMO_PlayerPrefs.GetInt("UseTouchScreen", 0) == 1;
				m_currentSettings.RemoveShopLimit = UMO_PlayerPrefs.GetInt("RemoveShopLimit", 0) == 1;
				m_currentSettings.RemoveCrystalLimit = UMO_PlayerPrefs.GetInt("RemoveCrystalLimit", 0) == 1;
				m_currentSettings.DumpStringUsed = UMO_PlayerPrefs.GetInt("DumpStringUsed", 0) == 1;
				m_currentSettings.ShowStringUsed = UMO_PlayerPrefs.GetInt("ShowStringUsed", 0) == 1;
				m_currentSettings.UseTmpLocalizationFiles = UMO_PlayerPrefs.GetInt("UseTmpLocalizationFiles", 0) == 1;
				m_currentSettings.Language = UMO_PlayerPrefs.GetString("Language", "");
				m_currentSettings.WorkerThreadPriorityNormal = UMO_PlayerPrefs.GetInt("WorkerThreadPriorityNormal", 0) == 1;
				m_currentSettings.WorkerThreadUseCoroutine = UMO_PlayerPrefs.GetInt("WorkerThreadUseCoroutine", 0) == 1;
				m_currentSettings.EnableMusicSecondDisplay = UMO_PlayerPrefs.GetInt("EnableMusicSecondDisplay", 1) == 1;
				m_currentSettings.EnableMusicThirdDisplay = UMO_PlayerPrefs.GetInt("EnableMusicThirdDisplay", 1) == 1;
				m_currentSettings.MusicFirstDisplayType = UMO_PlayerPrefs.GetInt("MusicFirstDisplayType", 2);
				m_currentSettings.MusicSecondDisplayType = UMO_PlayerPrefs.GetInt("MusicSecondDisplayType", 1);
				m_currentSettings.MusicThirdDisplayType = UMO_PlayerPrefs.GetInt("MusicThirdDisplayType", 0);
				m_currentSettings.UseChineseFont = UMO_PlayerPrefs.GetInt("UseChineseFont", 1) == 1;
				m_currentSettings.EnableARDebugInfo = UMO_PlayerPrefs.GetInt("EnableARDebugInfo", 0) == 1;
				m_currentSettings.ReapeatLoginBonusEveryYear = UMO_PlayerPrefs.GetInt("ReapeatLoginBonusEveryYear", 1) == 1;
				m_currentSettings.DisablePrismDivaUniqueCheck = UMO_PlayerPrefs.GetInt("DisablePrismDivaUniqueCheck", 0) == 1;
				m_currentSettings.FpsLimit = UMO_PlayerPrefs.GetInt("FpsLimit", 60);
				m_currentSettings.LoadConcurrency = UMO_PlayerPrefs.GetInt("LoadConcurrency", 6);
				m_currentSettings.LoadMemoryBudgetMB = UMO_PlayerPrefs.GetInt("LoadMemoryBudgetMB", 256);
				m_currentSettings.LoadProfiling = UMO_PlayerPrefs.GetInt("LoadProfiling", 0) == 1;
				m_currentSettings.LoadBoost = UMO_PlayerPrefs.GetInt("LoadBoost", 1) == 1;
				m_currentSettings.KeepMenuIcons = UMO_PlayerPrefs.GetInt("KeepMenuIcons", 1) == 1;
				m_currentSettings.HighQualityRendering = UMO_PlayerPrefs.GetInt("HighQualityRendering", 1) == 1;
				m_currentSettings.HighQualityDivaPhysics = UMO_PlayerPrefs.GetInt("HighQualityDivaPhysics", 1) == 1;
				m_currentSettings.StageLightBoost = UMO_PlayerPrefs.GetInt("StageLightBoost", 0) == 1;
				m_currentSettings.HighNearClip = UMO_PlayerPrefs.GetInt("HighNearClip", 1) == 1;

#if (UNITY_ANDROID && !UNITY_EDITOR) || DEBUG_ANDROID_FILESYSTEM
				m_currentSettings.DataDirectory = Application.persistentDataPath + "/data/";
#endif
			}
			return m_currentSettings;
		}
	}

	public void Save()
	{
        UMO_PlayerPrefs.SetInt("CanSkipSongs", m_currentSettings.CanSkipUnplayedSongs ? 1 : 0);
        UMO_PlayerPrefs.SetInt("InvincibleMode", m_currentSettings.IsInvincibleCheat ? 1 : 0);
        UMO_PlayerPrefs.SetInt("ForcePerfect", m_currentSettings.ForcePerfectNote ? 1 : 0);
        UMO_PlayerPrefs.SetInt("DisableNoteSound", m_currentSettings.DisableNoteSound ? 1 : 0);
        UMO_PlayerPrefs.SetInt("DisableWatermark", m_currentSettings.DisableWatermark ? 1 : 0);
        UMO_PlayerPrefs.SetInt("MinigameAutoPlay", m_currentSettings.MinigameAutoPlay ? 1 : 0);
        UMO_PlayerPrefs.SetInt("DisplayIdInName", m_currentSettings.DisplayIdInName ? 1 : 0);
        UMO_PlayerPrefs.SetInt("EnableInfoLog", m_currentSettings.EnableInfoLog ? 1 : 0);
        UMO_PlayerPrefs.SetInt("EnableErrorLog", m_currentSettings.EnableErrorLog ? 1 : 0);
        UMO_PlayerPrefs.SetInt("DisableCrywareLowLatency", m_currentSettings.DisableCrywareLowLatency ? 1 : 0);
		UMO_PlayerPrefs.SetInt("UseTouchScreen", m_currentSettings.UseTouchScreen ? 1 : 0);
		UMO_PlayerPrefs.SetInt("RemoveShopLimit", m_currentSettings.RemoveShopLimit ? 1 : 0);
		UMO_PlayerPrefs.SetInt("RemoveCrystalLimit", m_currentSettings.RemoveCrystalLimit ? 1 : 0);
		UMO_PlayerPrefs.SetInt("DumpStringUsed", m_currentSettings.DumpStringUsed ? 1 : 0);
		UMO_PlayerPrefs.SetInt("ShowStringUsed", m_currentSettings.ShowStringUsed ? 1 : 0);
		UMO_PlayerPrefs.SetInt("UseTmpLocalizationFiles", m_currentSettings.UseTmpLocalizationFiles ? 1 : 0);
		UMO_PlayerPrefs.SetString("Language", m_currentSettings.Language);
		UMO_PlayerPrefs.SetInt("WorkerThreadPriorityNormal", m_currentSettings.WorkerThreadPriorityNormal ? 1 : 0);
		UMO_PlayerPrefs.SetInt("WorkerThreadUseCoroutine", m_currentSettings.WorkerThreadUseCoroutine ? 1 : 0);
		UMO_PlayerPrefs.SetInt("DisableMaxVopFastCompletionLimit", m_currentSettings.DisableMaxVopFastCompletionLimit ? 1 : 0);
		UMO_PlayerPrefs.SetInt("DisableHeadRotation", m_currentSettings.DisableHeadRotation ? 1 : 0);
		UMO_PlayerPrefs.SetInt("EnableMusicSecondDisplay", m_currentSettings.EnableMusicSecondDisplay ? 1 : 0);
		UMO_PlayerPrefs.SetInt("EnableMusicThirdDisplay", m_currentSettings.EnableMusicThirdDisplay ? 1 : 0);
		UMO_PlayerPrefs.SetInt("MusicFirstDisplayType", m_currentSettings.MusicFirstDisplayType);
		UMO_PlayerPrefs.SetInt("MusicSecondDisplayType", m_currentSettings.MusicSecondDisplayType);
		UMO_PlayerPrefs.SetInt("MusicThirdDisplayType", m_currentSettings.MusicThirdDisplayType);
		UMO_PlayerPrefs.SetInt("UseChineseFont", m_currentSettings.UseChineseFont ? 1 : 0);
		UMO_PlayerPrefs.SetInt("EnableARDebugInfo", m_currentSettings.EnableARDebugInfo ? 1 : 0);
		UMO_PlayerPrefs.SetInt("ReapeatLoginBonusEveryYear", m_currentSettings.ReapeatLoginBonusEveryYear ? 1 : 0);
		UMO_PlayerPrefs.SetInt("DisablePrismDivaUniqueCheck", m_currentSettings.DisablePrismDivaUniqueCheck ? 1 : 0);
		UMO_PlayerPrefs.SetInt("FpsLimit", m_currentSettings.FpsLimit);
		UMO_PlayerPrefs.SetInt("LoadConcurrency", m_currentSettings.LoadConcurrency);
		UMO_PlayerPrefs.SetInt("LoadMemoryBudgetMB", m_currentSettings.LoadMemoryBudgetMB);
		UMO_PlayerPrefs.SetInt("LoadProfiling", m_currentSettings.LoadProfiling ? 1 : 0);
		UMO_PlayerPrefs.SetInt("LoadBoost", m_currentSettings.LoadBoost ? 1 : 0);
		UMO_PlayerPrefs.SetInt("KeepMenuIcons", m_currentSettings.KeepMenuIcons ? 1 : 0);
		UMO_PlayerPrefs.SetInt("HighQualityRendering", m_currentSettings.HighQualityRendering ? 1 : 0);
		UMO_PlayerPrefs.SetInt("HighQualityDivaPhysics", m_currentSettings.HighQualityDivaPhysics ? 1 : 0);
		UMO_PlayerPrefs.SetInt("StageLightBoost", m_currentSettings.StageLightBoost ? 1 : 0);
		UMO_PlayerPrefs.SetInt("HighNearClip", m_currentSettings.HighNearClip ? 1 : 0);
		UMO_PlayerPrefs.Save();
	}

	public bool IsPathValid()
	{
		if (!string.IsNullOrEmpty(DataWebServerURL))
			return true;
		if (!string.IsNullOrEmpty(DataDirectory))
		{
			if (Directory.Exists(DataDirectory))
			{
				if (Directory.Exists(Path.Combine(DataDirectory, "android")) && Directory.Exists(Path.Combine(DataDirectory, "db")))
					return true;
			}
		}
		string path = Path.GetFullPath("../Tools/Data");
		if (Directory.Exists(path))
		{
			if (Directory.Exists(Path.Combine(path, "android")) && Directory.Exists(Path.Combine(path, "db")))
			{
#if UNITY_EDITOR
				if (EditorUtility.DisplayDialog("Game data found", "Game data found in directory " + path + ", use it ?", "Yes", "No"))
#endif
				{
					DataDirectory = path;
					return true;
				}
				return false;
			}
		}
		path = Path.GetFullPath("../Data");
		if (Directory.Exists(path))
		{
			if (Directory.Exists(Path.Combine(path, "android")) && Directory.Exists(Path.Combine(path, "db")))
			{
#if UNITY_EDITOR
				if (EditorUtility.DisplayDialog("Game data found", "Game data found in directory " + path + ", use it ?", "Yes", "No"))
#endif
				{
					DataDirectory = path;
					return true;
				}
				return false;
			}
		}
		return false;
	}

	//public bool ForceDivaUnlock = true;
	//public bool ForceCostumeUnlock = true;
	//public bool ForceSongUnlock = true;
	//public bool ForceCardsUnlock = true;
	//public bool ForceValkyrieUnlock = true;
	//public bool ForceSimulationOpen = true;
	//public bool ForceAllStoryMusicUnlock = true;
	//public int ForcePlayerLevel = 90;
	public bool CanSkipUnplayedSongs { get; set; }
	public bool DisableCrywareLowLatency { get; set; }
	public bool RemoveHomeBgDateLimit = false;
	public bool DisableMaxVopFastCompletionLimit{ get; set; }
	public bool DisableHeadRotation{ get; set; }

	public int FpsLimit { get; set; }

	public static readonly int[] FpsLimitValues = { 30, 60, 120, 144, 240, 300 };

	// 文件加载：同时在飞的请求数，以及在飞请求占用的压缩数据字节上限（MB）。
	// 实际 RAM 峰值约为该上限的 2-3 倍（WWW 缓冲 + AssetBundle 解包副本 + 取出的资源）。
	public int LoadConcurrency { get; set; }
	public static readonly int[] LoadConcurrencyValues = { 1, 2, 4, 6, 8, 12, 16 };
	public int LoadMemoryBudgetMB { get; set; }
	public static readonly int[] LoadMemoryBudgetValues = { 64, 128, 256, 512, 1024 };

	// 加载画像：打开后每次加载队列排空时打一行统计（请求数、字节、总耗时、IO 耗时、解密耗时）。
	public bool LoadProfiling { get; set; }

	// 加载期间临时拉高帧率：Unity 的异步操作（AssetBundle 解包、异步场景加载）跟着帧推进，
	// 帧率上限会变成加载时间的下限。加载时临时提升帧率，让加载速度与用户设置的帧率脱钩。
	public bool LoadBoost { get; set; }

	// 菜单图标常驻：切场景时原本会把菜单的 Logo / diva 图标缓存整个释放，
	// 下次进菜单要重新建 Material、重新上传贴图（实测约 0.6 秒）。这些贴图很小，
	// 且取图后 bundle 已经提前卸载，保留它们不会让 bundle 内存涨上去。
	public bool KeepMenuIcons { get; set; }

	// 画质增强：提高 Unity 内置的 lodBias / 各向异性 / 抗锯齿。原版按设备档位压得很低。
	public bool HighQualityRendering { get; set; }

	// Live 高质骨骼：绕过原版按玩家画质选项降级到 Low 的处理，强制 High。
	public bool HighQualityDivaPhysics { get; set; }

	// 舞台灯光增强：diva / stage 灯光颜色统一乘 1.06，画面更亮。
	public bool StageLightBoost { get; set; }

	// Live 近裁剪 0.3：把世界相机 nearClipPlane 从 0.1 提到 0.3，深度精度约 ×3。
	public bool HighNearClip { get; set; }

	private const int LoadBoostFrameRate = 300;
	private static int s_requestedFrameRate = 60;
	private static int s_loadBoostCount;

	public static void BeginLoadBoost()
	{
		s_loadBoostCount++;
		if (s_loadBoostCount == 1)
			CurrentSettings.ApplyFpsLimitNow();
	}

	public static void EndLoadBoost()
	{
		if (s_loadBoostCount <= 0)
			return;
		s_loadBoostCount--;
		if (s_loadBoostCount == 0)
			CurrentSettings.ApplyFpsLimitNow();
	}

	// 场景请求的帧率原本只有两档：30（菜单 / AR / Adv，省电）和 60（需要流畅的场景）。
	// 现在选项里的值优先，场景请求值只在选项未设置时兜底。
	public int ApplyFpsLimit(int requested)
	{
		// 选项是全局帧率上限：菜单 / AR / Adv 原本请求 30fps 的也跟随设置，
		// 否则在菜单里改这个值完全看不到效果。FpsLimit 未设置时才退回场景请求值。
		s_requestedFrameRate = requested;
		int fps = FpsLimit > 0 ? FpsLimit : requested;
		if (s_loadBoostCount > 0 && LoadBoost && fps < LoadBoostFrameRate)
			fps = LoadBoostFrameRate;
		return fps;
	}

	// 在选项里改完立即生效（不必等切场景）。
	public void ApplyFpsLimitNow()
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = ApplyFpsLimit(s_requestedFrameRate);
	}

	public bool IsInvincibleCheat { get; set; }
	public bool ForcePerfectNote { get; set; }

	public bool EnableMusicSecondDisplay { get; set; }
	public bool EnableMusicThirdDisplay { get; set; }
	public int MusicFirstDisplayType { get; set; }
	public int MusicSecondDisplayType { get; set; }
	public int MusicThirdDisplayType { get; set; }

	[Header("Live")]
	public bool ForceLiveValkyrieMode = false;
	public bool ForceLiveDivaMode = false;
	public bool ForceLiveAwakenDivaMode = false;

	//public bool AddBigScore = false;

	public KeyCode Lane1Touch = KeyCode.S;
	public KeyCode Lane2Touch = KeyCode.D;
	public KeyCode Lane3Touch = KeyCode.F;
	public KeyCode Lane4Touch = KeyCode.H;
	public KeyCode Lane5Touch = KeyCode.J;
	public KeyCode Lane6Touch = KeyCode.K;
	public KeyCode ActiveSkillTouch = KeyCode.Space;
	public KeyCode Fullscreen = KeyCode.F11;

	//public bool ForceCutin = true;
	public bool DisableNoteSound { get; set; }
	public bool DisableWatermark { get; set; }
	[Header("S-Live")]
	public bool DisableMovies = false;

	[Header("Local directory where the android directory with asset bundle is. Accept crypted and decrypted bundle.")]
	public string DataDirectory;
	[Header("Web url where the game server is running (answering game request). Leave empty to run with offline simulated webserver.")]
	[HideInInspector]
	public string WebServerURL;
	[Header("Web url where the android directory with asset bundle is. If left empty, DataDirectory should be set and with all the datas.")]
	public string DataWebServerURL;

	public bool SLiveViewerRequest { get; set; }
	public bool SLiveViewer { get; set; }

	[Header("FullScreen")]
	public Rect FullScreenPositionAndSizeOverride = new Rect(-1, -1, -1, -1);

	[Header("Debug")]

	public int MinLogError = 1;
	public int MinLogWarning = 1;
	public int MinLogInfo = 1;

	public bool LoadRawDatabase = false;
	public bool EnableProfileSaveCheck = false;
	public bool EnableLocalSaveCheck = false;
	public bool EnableDebugStopCoroutine = false;
	public bool EnableDebugSkills = false;
	public bool MinigameAutoPlay { get; set; }
	public bool DisplayIdInName { get; set; }
	public bool EnableInfoLog { get; set; }
	public bool EnableErrorLog { get; set; }
	public bool UseTouchScreen { get; set; }
	public bool RemoveShopLimit { get; set; }
	public bool RemoveCrystalLimit { get; set; }
	public bool DumpStringUsed { get; set; }
	public bool ShowStringUsed { get; set; }
	public bool DisablePrismDivaUniqueCheck { get; set; }

	public bool UseTmpLocalizationFiles { get; set; }
	public string Language { get; set; }
	public bool UseChineseFont { get; set; }
	public bool WorkerThreadPriorityNormal { get; set; }
	public bool WorkerThreadUseCoroutine { get; set; }
	public bool EnableARDebugInfo { get; set; }

	public bool ReapeatLoginBonusEveryYear { get; set; }

	public bool UnlimitedEvent { get; set; } = true;

	public SmartFormatter SmartFormatter
	{
		get => m_SmartFormat;
		set => m_SmartFormat = value;
	}
	SmartFormatter m_SmartFormat = Smart.CreateDefaultSmartFormat();

	public string GetMusicName(int idx, string str_translated, string str_kanji, string str_rom)
	{
		string[] strs = {str_kanji, str_rom, str_translated};
		switch(idx)
		{
			case 1:
				return EnableMusicSecondDisplay ? strs[MusicSecondDisplayType] : "";
			case 2:
				return EnableMusicThirdDisplay ? strs[MusicThirdDisplayType] : "";
		}
		return strs[MusicFirstDisplayType];
	}
}

#if UNITY_EDITOR
public class PopUpAssetInspector : EditorWindow
{
	private Object asset;
	private Editor assetEditor;

	public static PopUpAssetInspector Create(Object asset)
	{
		var window = GetWindow<PopUpAssetInspector>(typeof(PopUpAssetInspector));
		window.asset = asset;
		window.assetEditor = Editor.CreateEditor(asset);
		return window;
	}

	Vector2 scrollPos = Vector2.zero;

	private void OnGUI()
	{
		GUI.enabled = false;
		asset = EditorGUILayout.ObjectField("Asset", asset, asset.GetType(), false);
		GUI.enabled = true;

		EditorGUILayout.BeginVertical(EditorStyles.helpBox);
		scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
		assetEditor.OnInspectorGUI();
		EditorGUILayout.EndScrollView();
		EditorGUILayout.EndVertical();
	}
}
#endif
