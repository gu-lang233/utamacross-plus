using UnityEngine;
using XeSys;
using System.Collections.Generic;
using CriWare;
using XeApp.Game.Common;

public class BDFPCPHIJCN : LBHFILLFAGA
{
	private WWW IEJJKNOEKLM; // 0x4C
	// UMO: 普通文件不再走 WWW（file:// 会多一次托管堆拷贝，且每帧轮询），改为后台线程直接读盘。
	private byte[] UMO_rawData;
	private volatile bool UMO_readDone;
	private volatile bool UMO_readFailed;
	private bool UMO_reading;
	private int LGADCGFMLLD_step; // 0x50
	private AssetBundleCreateRequest NMNCMNNPNCI; // 0x54

#if UNITY_EDITOR || UNITY_STANDALONE
	bool m_DownloadingFile = false;
#endif
	// RVA: 0xC70568 Offset: 0xC70568 VA: 0xC70568
	public BDFPCPHIJCN(string _CJEKGLGBIHF_path, string BOPDLODALFD_withoutPlarformPath, FileLoadedPostProcess OGLMMENAJFL_onSuccess, FileLoadedPostProcess GOIHDOPGPCE_onFail, Dictionary<string, string> JBKMAPLCBMO_arg, int HNKPENAFDKA_argValue, FileLoadInfo LAMFBMFNOFP_fi, bool ALJGNAPELAH)
        : base(_CJEKGLGBIHF_path,BOPDLODALFD_withoutPlarformPath,OGLMMENAJFL_onSuccess,GOIHDOPGPCE_onFail,JBKMAPLCBMO_arg,HNKPENAFDKA_argValue,LAMFBMFNOFP_fi)
    {
		return;
    }

	// RVA: 0xC70630 Offset: 0xC70630 VA: 0xC70630 Slot: 4
	public override void BDALHEMDIDC_DoStart()
	{
		UMO_reading = false;
		UMO_readDone = false;
		UMO_readFailed = false;
		UMO_rawData = null;
		if(Common.IsStreamingAssetsPath(HHHEFALNMJO_mPath))
		{
			IEJJKNOEKLM = new WWW(Application.streamingAssetsPath + HHHEFALNMJO_mPath);
		}
		else
		{
#if UNITY_EDITOR || UNITY_STANDALONE
			m_DownloadingFile = true;
			FileSystemProxy.TryInstallFile(HHHEFALNMJO_mPath, (string newPath) =>
			{
				StartReadFile(newPath);
				m_DownloadingFile = false;
			});
#else
			StartReadFile(FileSystemProxy.ConvertPath(HHHEFALNMJO_mPath));
#endif
		}
		LGADCGFMLLD_step = 0;
	}

	// UMO: 供 BDFPCPHIJCN 包头扫描使用；返回值语义与旧的内联循环完全一致。
	private static int UMO_FindEngineTag(byte[] data, int limit)
	{
		if (limit > data.Length - 5)
			limit = data.Length - 5;
		int pos = -1;
		int valCnt = 0;
		for(int i = 0; i < limit; i++)
		{
			if (data[i] == '2' && data[i + 1] == '0' && data[i + 2] == '1' && data[i + 3] == '8' && data[i + 4] == '.')
			{
				valCnt++;
				if(valCnt == 2)
				{
					pos = i;
					while(pos < data.Length && data[pos] != 0)
						pos++;
					if(pos >= data.Length - 1)
					{
						pos = -1;
					}
					else
					{
						pos++;
						if(data[pos] != 13)
							pos = -1;
					}
					break;
				}
			}
		}
		return pos;
	}
	private void StartReadFile(string path)
	{
		UMO_readDone = false;
		UMO_readFailed = false;
		UMO_rawData = null;
		UMO_reading = true;
		System.Threading.ThreadPool.QueueUserWorkItem(ReadFileWorker, path);
	}

	private void ReadFileWorker(object state)
	{
		string path = (string)state;
		try
		{
			UMO_rawData = System.IO.File.ReadAllBytes(path);
		}
		catch(System.Exception e)
		{
			Debug.LogError("Read file failed " + path + " : " + e.Message);
			UMO_rawData = null;
			UMO_readFailed = true;
		}
		UMO_readDone = true;
	}

	// // RVA: 0xC70770 Offset: 0xC70770 VA: 0xC70770 Slot: 5
	public override bool GDEMPLAOGKK_IsDone()
	{
#if UNITY_EDITOR || UNITY_STANDALONE
		if (m_DownloadingFile)
			return false;
#endif
		if(FHHAFJMELMD_alreadyLoading)
		{
			return true;
		}
		if(UMO_reading)
			return UMO_readDone;
		return IEJJKNOEKLM != null && IEJJKNOEKLM.isDone;
	}

	// // RVA: 0xC707B4 Offset: 0xC707B4 VA: 0xC707B4 Slot: 6
	public override string LKPOPGJLPAJ_GetErrorStr()
	{
		if(UMO_reading)
			return UMO_readFailed ? "File read failed" : null;
		if(IEJJKNOEKLM != null)
			return IEJJKNOEKLM.error;
		return null;
	}

	// // RVA: 0xC707CC Offset: 0xC707CC VA: 0xC707CC Slot: 9
	public override bool MLMEOLAEJEL_DoLoadData()
	{
#if UNITY_EDITOR || UNITY_STANDALONE
		if (m_DownloadingFile)
			return false;
#endif
		if(!FHHAFJMELMD_alreadyLoading)
		{
			if(LGADCGFMLLD_step == 2)
			{
				return false;
			}
			else if(LGADCGFMLLD_step == 1)
			{
				TodoLogger.Log(TodoLogger.Filesystem, "Bundle wait for load in memory");
				if(NMNCMNNPNCI.isDone)
				{
					if(NMNCMNNPNCI.assetBundle == null)
					{
						NMNCMNNPNCI = null;
						TodoLogger.LogError(TodoLogger.Filesystem, "Error loading bundle");
						LGADCGFMLLD_step = 2;
						PopupWindowControl control = PopupWindowManager.Show(PopupWindowManager.CrateTextContent("UMO", SizeType.Large, "Error loading asset bundle \n"+HHHEFALNMJO_mPath+"\nReplace it and retry or relaunch the game and enable Integrity Check.", 
						new ButtonInfo[1]
						{
							new ButtonInfo() { Label = PopupButton.ButtonLabel.Retry, Type = PopupButton.ButtonType.Positive }
						}
						, false, true), (PopupWindowControl control_, PopupButton.ButtonType t, PopupButton.ButtonLabel label) =>
						{
							BDALHEMDIDC_DoStart();
						}, null, null, null, true, true, false, null, null, null, null, null);
						return false;
					}
					else
					{
						TodoLogger.Log(TodoLogger.Filesystem, "Bundle loaded in memory");
						IMGIFJHHEED_fro.assetBundle = NMNCMNNPNCI.assetBundle;
						NMNCMNNPNCI = null;
					}
				}
				else
				{
					return false;
				}
			}
			else if(LGADCGFMLLD_step == 0)
			{
				byte[] data = UMO_reading ? UMO_rawData : (IEJJKNOEKLM != null ? IEJJKNOEKLM.bytes : null);
				if(data == null)
					data = new byte[0];
				if(!BBGDFKAPJHN(data))
				{
					if(DMKAFCEJFDG_decryptor == null)
					{
						Debug.LogError("decryptor is null");
					}
					bool umoProfile = RuntimeSettings.CurrentSettings.LoadProfiling;
					long umoStartTicks = umoProfile ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
					DMKAFCEJFDG_decryptor.CLNHGLGOKPF_Decrypt(data);
					if(umoStartTicks != 0)
					{
						double umoMs = (System.Diagnostics.Stopwatch.GetTimestamp() - umoStartTicks) * 1000.0 / (double)System.Diagnostics.Stopwatch.Frequency;
						XeSys.File.CriFileRequestManager.UmoLoadStats.AddDecrypt(umoMs);
					}
					if(!BBGDFKAPJHN(data))
					{
						Debug.LogError("decrypt failed");
					}
				}
				TodoLogger.Log(TodoLogger.Filesystem, "Bundle decrypted, start load in memory");
				//#region UMO
				// Convert android bundle to Window / Linux bundle
				//#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN || UNITY_STANDALONE_LINUX || UNITY_EDITOR_LINUX
#if !UNITY_EDITOR && (UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX) // Load Bug with stage bundle
				// UMO: 引擎标签在包头，先只扫前 4KB，找不到再退回全包扫描
				int pos = UMO_FindEngineTag(data, 4096);
				if (pos == -1 && data.Length - 5 > 4096)
					pos = UMO_FindEngineTag(data, data.Length - 5);

				if (pos == -1)
					UnityEngine.Debug.LogError("Asset bundle " + HHHEFALNMJO_mPath + " is not in android format");
				else
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
					data[pos] = 19;
#elif UNITY_STANDALONE_LINUX || UNITY_EDITOR_LINUX
					data[pos] = 17;
#endif
#endif
				//#endregion
				NMNCMNNPNCI = AssetBundle.LoadFromMemoryAsync(data);
				LGADCGFMLLD_step = 1;
				return false;
			}
		}
		return base.MLMEOLAEJEL_DoLoadData();
	}

	// // RVA: 0xC70AB0 Offset: 0xC70AB0 VA: 0xC70AB0 Slot: 11
	public override void PAHHAMPDBFP()
	{
		if(FHHAFJMELMD_alreadyLoading)
			return;
		if(IEJJKNOEKLM != null)
		{
			IEJJKNOEKLM.Dispose();
			IEJJKNOEKLM = null;
		}
		UMO_reading = false;
		UMO_rawData = null;
		UMO_readDone = false;
		base.PAHHAMPDBFP();
	}

	// // RVA: 0xC70AF8 Offset: 0xC70AF8 VA: 0xC70AF8 Slot: 12
	public override void DKNGPHJKGAP()
	{
		if(FHHAFJMELMD_alreadyLoading)
			return;
		if(IEJJKNOEKLM != null)
		{
			IEJJKNOEKLM.Dispose();
			IEJJKNOEKLM = null;
		}
		base.DKNGPHJKGAP();
	}

	// // RVA: 0xC70B40 Offset: 0xC70B40 VA: 0xC70B40 Slot: 13
	public override void JNDNHPEIMEI()
	{
		if(IMGIFJHHEED_fro.assetBundle == null)
		{
			return;
		}
		IMGIFJHHEED_fro.assetBundle.Unload(false);
		IMGIFJHHEED_fro.assetBundle = null;
	}
}
