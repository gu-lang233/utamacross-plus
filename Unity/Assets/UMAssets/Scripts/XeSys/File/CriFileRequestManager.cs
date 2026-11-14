using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace XeSys.File
{
	internal class CriFileRequestManager : MonoBehaviour
	{
		public enum IFDILJEGCLD
		{
			NFFGMBBNNPH_0_None = 0,
			IADCGKMLFFE_Execute = 1,
			MKEJFPFGLCF_Failed = 2,
			JKONMHNBGLL_Cancel = 3,
		}

		private int EAABKFGHKBG_TryCount = 3; // 0x14
		private float ICDEFIIADDO_Timeout = 80.0f; // 0x18
		private int EOBEHIILNPF = 64; // 0x1C
		[SerializeField]
		private bool emulation; // 0x24
		[SerializeField]
		private float emulationWait = 1.0f; // 0x28
		private List<LBHFILLFAGA> CEKHMLAEKIK; // 0x2C
		private List<LBHFILLFAGA> MEDMPJHJNBJ; // 0x30
		private bool LEDAPFHKIMD_RequestCancel; // 0x34
		private bool OALKCHOADBI_NeedRestart; // 0x35
		private int LMKJAHNKELA; // 0x38
		[SerializeField]
		private int loadCountLimit = 1; // 0x3C
		private const byte JDPJHJKJOEN = 0;
		private const byte OEMHNAGJKIA = 1;
		private const byte GPBEJLIAAHM = 2;
		private const byte JELCBLNFEMN = 3;
		private const byte HHLHLDFAHLM = 4;
		private const byte HBPDDBDJGBI = 5;
		private const byte OOFGFPEEPOC = 6;

		public static CriFileRequestManager HHCJCDFCLOB_Instance { get; set; } // 0x0 LGMPACEDIJF NKACBOEHELJ OKPMHKNCNAL
		public Func<bool> GOEAHKDGBBH { get; set; } // 0xC MFPBFPMEGLH CIHOBBNBGMD NPGIEMFFFIO
		public Func<string, bool> JPNMBNEHBOC { get; set; } // 0x10 PLEOGKLBFOE PNNNJDJIOBD CODNMFLLEPN
		public static Action PKEPDCMJKGF { get; set; } // 0x4 LLHEBHLOMGK LJCCPPIBKCM ACBCAFEDELI
		public static Action<LBHFILLFAGA> HMACMKFKHFG { get; set; } // 0x8 AAIDMLJLOLL HDILEKDDLBP DJCPECPNLNN
		public static Action<LBHFILLFAGA> CCGJIEMDFAI { get; set; } // 0xC GMMAAGMCBDH JHDCDJOKGMM FPOIIPBFKON
		public IFDILJEGCLD NFABHMNAODN { get; set; } // 0x40 JGIJJAMABPM IMJKHFFDNEG KDJNMIHJEIL

		public bool Unused() { return LMKJAHNKELA == 0 && emulationWait == 0 && loadCountLimit == 0; }

		// // RVA: 0x2038238 Offset: 0x2038238 VA: 0x2038238
		private void Awake()
		{
			DontDestroyOnLoad(this);
			HHCJCDFCLOB_Instance = this;
			NFABHMNAODN = IFDILJEGCLD.NFFGMBBNNPH_0_None;
			LEDAPFHKIMD_RequestCancel = false;
			CEKHMLAEKIK = new List<LBHFILLFAGA>(EOBEHIILNPF);
			MEDMPJHJNBJ = new List<LBHFILLFAGA>(EOBEHIILNPF);
			LMKJAHNKELA = 0;
			GOEAHKDGBBH = null;
		}

		// // RVA: 0x2038380 Offset: 0x2038380 VA: 0x2038380
		public static GameObject HEGEKFMJNCC(CriFileRequestManager JKAMBKCKIPP)
		{
			if(HHCJCDFCLOB_Instance == null)
			{
				if(JKAMBKCKIPP != null)
				{
					GameObject go = GameObject.Find("CriFileRequestManager");
					if(go == null)
					{
						CriFileRequestManager crm = Instantiate(JKAMBKCKIPP);
						go = crm.gameObject;
						go.name = "CriFileRequestManager";
					}
					return go;
				}	
			}
			return null;
		}

		// // RVA: 0x20385A8 Offset: 0x20385A8 VA: 0x20385A8
		private void Update()
		{
			return;
		}

		// // RVA: 0x20385AC Offset: 0x20385AC VA: 0x20385AC
		public void ELFMKCOKNHK_AddRequest(LBHFILLFAGA _COJNCNGHIJC_Req)
		{
			if(JPNMBNEHBOC != null)
				JPNMBNEHBOC(_COJNCNGHIJC_Req.BOPDLODALFD_withoutPlarformPath);
			CEKHMLAEKIK.Add(_COJNCNGHIJC_Req);
		}

		// // RVA: 0x2038664 Offset: 0x2038664 VA: 0x2038664
		// public bool MGLNBBJOCFO() { }

		// // RVA: 0x2038674 Offset: 0x2038674 VA: 0x2038674
		// public bool KKNPHHFBKOE() { }

		// // RVA: 0x2038688 Offset: 0x2038688 VA: 0x2038688
		public void IPGGCCPIMMI_Cancel()
		{
			LEDAPFHKIMD_RequestCancel = true;
		}

		// // RVA: 0x2038694 Offset: 0x2038694 VA: 0x2038694
		public void LFBFKKKCMNM_TryExecute()
		{
			if(CEKHMLAEKIK.Count != 0)
			{
				if(NFABHMNAODN == IFDILJEGCLD.IADCGKMLFFE_Execute)
					OALKCHOADBI_NeedRestart = true;
				else
				{
					MEDMPJHJNBJ.Clear();
					for(int i = 0; i < CEKHMLAEKIK.Count; i++)
					{
						MEDMPJHJNBJ.Add(CEKHMLAEKIK[i]);
					}
					CEKHMLAEKIK.Clear();
					NFABHMNAODN = IFDILJEGCLD.IADCGKMLFFE_Execute;
					this.StartCoroutineWatched(IALIHGPHLPH_Execute());
				}
			}
		}

		// // RVA: 0x2038954 Offset: 0x2038954 VA: 0x2038954
		private bool BNOGEKDDEIB(string _CJEKGLGBIHF_path)
		{
			return false;
		}

		// // RVA: 0x203895C Offset: 0x203895C VA: 0x203895C
		private bool LDMEFPHAABD(string _CJEKGLGBIHF_path)
		{
			return true;
		}

		// 一个正在加载的请求：0 = 等 IO / 解包完成，1 = 等资源加载回调结束，2 = 收尾。
		private class CRequestJob
		{
			public LBHFILLFAGA req;
			public long estimatedBytes;
			public int stage;
			public float phaseStartedAt;
			public float startedAt;
		}

		// 数据文件路径里的 "!s00x..z!" 是 CDN 哈希标记，磁盘上是去掉标记的明文文件名。
		private static readonly System.Text.RegularExpressions.Regex s_hashTagRegex =
			new System.Text.RegularExpressions.Regex("!s[0-9a-fA-F]+z!");

		// 估算一次请求占用的压缩数据量，用于内存预算；拿不到大小就按 0 算（不阻塞调度）。
		private static long EstimateRequestBytes(LBHFILLFAGA _req)
		{
			try
			{
				string path = _req.HHHEFALNMJO_mPath;
				if(string.IsNullOrEmpty(path))
					return 0;
				path = path.Replace('\\', '/');
				if(path.Contains("!s"))
					path = s_hashTagRegex.Replace(path, "");
				path = path.Replace("[SERVER_DATA_PATH]", "");
				if(path.StartsWith("/"))
					path = path.Substring(1);
				// 请求路径有两种形态：已经解析好的绝对路径（C:/.../data\android\x.xab），
				// 以及相对数据目录的路径（android/x.xab）。两种都试，取存在的那个。
				System.IO.FileInfo fi = new System.IO.FileInfo(path);
				if(fi.Exists)
					return fi.Length;
				string dir = RuntimeSettings.CurrentSettings.DataDirectory;
				if(string.IsNullOrEmpty(dir))
					return 0;
				dir = dir.Replace('\\', '/').TrimEnd('/');
				// 绝对路径常常挂在 persistentDataPath + "/data" 下面，而真实数据目录被
				// RuntimeSettings 换到了别处（FileSystemProxy.ConvertPath 就是这么重定向的），
				// 所以先照同样的方式把根前缀换成 DataDirectory 再 stat。
				string basePath = UnityEngine.Application.persistentDataPath.Replace('\\', '/').TrimEnd('/') + "/data";
				if(path.StartsWith(basePath))
				{
					string mapped = dir + path.Substring(basePath.Length);
					fi = new System.IO.FileInfo(mapped);
					if(fi.Exists)
						return fi.Length;
				}
				fi = new System.IO.FileInfo(dir + "/" + path);
				return fi.Exists ? fi.Length : 0;
			}
			catch(System.Exception)
			{
				return 0;
			}
		}

		// 并发加载：每帧把所有在飞请求各推进一步，而不是一次只等一个请求。
		// 加载总时长由 IO / 主线程处理量决定，帧率只影响每帧推进的次数。
		// [IteratorStateMachineAttribute] // RVA: 0x6937B0 Offset: 0x6937B0 VA: 0x6937B0
		// // RVA: 0x20388C8 Offset: 0x20388C8 VA: 0x20388C8
		private IEnumerator IALIHGPHLPH_Execute()
		{
			// private int GGPNEJDOELB; // 0x8
			// private object GMEFKDIEHCA; // 0xC
			// public CriFileRequestManager KIGBLACMODG; // 0x10
			// private CriFileRequestManager.IFDILJEGCLD IKCDCEKDGHP; // 0x14
			// private int BAGKENPNLJA; // 0x18
			// private LBHFILLFAGA BPOJOBICBAC; // 0x1C
			// private bool HAPBOLOABJI_hasFailed; // 0x20
			//0x2038B0C
			IFDILJEGCLD IKCDCEKDGHP = IFDILJEGCLD.NFFGMBBNNPH_0_None;
			List<CRequestJob> jobs = new List<CRequestJob>(16);
			int nextIndex = 0;
			bool abortAll = false;

			int concurrency = RuntimeSettings.CurrentSettings.LoadConcurrency;
			if(concurrency < 1)
				concurrency = 1;
			long budgetBytes = (long)RuntimeSettings.CurrentSettings.LoadMemoryBudgetMB * 1024L * 1024L;
			if(budgetBytes <= 0)
				budgetBytes = 256L * 1024L * 1024L;

			// 加载期间临时提高帧率上限：异步操作跟着帧推进，帧率会直接变成加载耗时的下限。
			// 只在成批请求时才提帧，单个小文件不值得抖动帧率。
			bool boosted = false;

			while(!abortAll)
			{
				bool wantBoost = MEDMPJHJNBJ.Count >= 4;
				if(wantBoost != boosted)
				{
					boosted = wantBoost;
					if(wantBoost)
						RuntimeSettings.BeginLoadBoost();
					else
						RuntimeSettings.EndLoadBoost();
				}

				if(LEDAPFHKIMD_RequestCancel)
				{
					for(int i = 0; i < jobs.Count; i++)
						jobs[i].req.NHJKENJIEME = 6;
					abortAll = true;
					break;
				}

				// 1) 在并发窗口与内存预算允许的范围内，尽量多发起请求
				while(nextIndex < MEDMPJHJNBJ.Count && jobs.Count < concurrency)
				{
					if(GOEAHKDGBBH != null && GOEAHKDGBBH())
						break;
					long inFlight = 0;
					for(int i = 0; i < jobs.Count; i++)
						inFlight += jobs[i].estimatedBytes;
					long estimate = EstimateRequestBytes(MEDMPJHJNBJ[nextIndex]);
					// 至少保证一个请求在飞，避免单个大包超预算后永远排不上
					if(jobs.Count > 0 && inFlight + estimate > budgetBytes)
						break;
					CRequestJob job = new CRequestJob();
					job.req = MEDMPJHJNBJ[nextIndex];
					job.estimatedBytes = estimate;
					job.stage = 0;
					job.phaseStartedAt = Time.realtimeSinceStartup;
					job.startedAt = job.phaseStartedAt;
					job.req.EBKOJBFMABH_elapsedTime = 0.0f;
					job.req.ODJCMJBNDOK_Start();
					jobs.Add(job);
					nextIndex++;
				}

				if(jobs.Count == 0 && nextIndex >= MEDMPJHJNBJ.Count)
					break;

				// 2) 推进所有在飞请求
				for(int j = jobs.Count - 1; j >= 0; j--)
				{
					CRequestJob job = jobs[j];
					LBHFILLFAGA req = job.req;

					if(job.stage == 0)
					{
						if(!req.GDEMPLAOGKK_IsDone())
						{
							if(Time.realtimeSinceStartup - job.phaseStartedAt < ICDEFIIADDO_Timeout)
								continue;
							req.IPGGCCPIMMI_Cancel();
							req.JKONMHNBGLL_Cancel();
							job.stage = 2;
						}
						else if(req.LKPOPGJLPAJ_GetErrorStr() == null)
						{
							req.EBKOJBFMABH_elapsedTime = 0.0f;
							req.GFCMEKDCCME_SetError();
							job.stage = 1;
							job.phaseStartedAt = Time.realtimeSinceStartup;
						}
						else
						{
							req.NHJKENJIEME = 4;
							job.stage = 2;
						}
					}

					if(job.stage == 1)
					{
						// 资源加载回调没有超时：与原实现一致，等到底
						if(!req.KIDJFNEGAHO_Ended())
							continue;
						req.GMHKEJMLDDJ();
						job.stage = 2;
					}

					// 3) 收尾：取消 / 成功 / 重试 / 失败
					if(req.GCPOIANJEOC_IsCanceled())
					{
						if(PKEPDCMJKGF != null)
							PKEPDCMJKGF();
						IKCDCEKDGHP = IFDILJEGCLD.JKONMHNBGLL_Cancel;
						abortAll = true;
						break;
					}
					if(req.INODGGFPKOE_IsSuccess())
					{
						req.PEFNBFCMIBL();
						jobs.RemoveAt(j);
					}
					else if(!EKAEAKACODC_CanRetry(req))
					{
						if(HMACMKFKHFG != null)
							HMACMKFKHFG(req);
						req.HICEMOLOKKF();
						req.JOCCKKMCPAC_Error();
						IKCDCEKDGHP = IFDILJEGCLD.MKEJFPFGLCF_Failed;
						jobs.RemoveAt(j);
					}
					else
					{
						req.EAABKFGHKBG_TryCount = req.EAABKFGHKBG_TryCount + 1;
						if(CCGJIEMDFAI != null)
							CCGJIEMDFAI(req);
						req.EBKOJBFMABH_elapsedTime = 0.0f;
						req.ODJCMJBNDOK_Start();
						job.stage = 0;
						job.phaseStartedAt = Time.realtimeSinceStartup;
					}
				}

				if(!abortAll)
					yield return null;
			}

			// 中止时把还在飞的请求一起收掉，避免半加载的 bundle 留在内存里
			for(int i = 0; i < jobs.Count; i++)
			{
				jobs[i].req.IPGGCCPIMMI_Cancel();
				jobs[i].req.JKONMHNBGLL_Cancel();
			}
			jobs.Clear();

			if(boosted)
				RuntimeSettings.EndLoadBoost();

			NFABHMNAODN = IKCDCEKDGHP;
			MEDMPJHJNBJ.Clear();
			LEDAPFHKIMD_RequestCancel = false;
			if(OALKCHOADBI_NeedRestart)
			{
				OALKCHOADBI_NeedRestart = false;
				LFBFKKKCMNM_TryExecute();
			}
		}

		// [IteratorStateMachineAttribute] // RVA: 0x693828 Offset: 0x693828 VA: 0x693828
		// // RVA: 0x2038984 Offset: 0x2038984 VA: 0x2038984
		// private IEnumerator NBCKHIAINIM_Coroutine_Execute() { }

		// // RVA: 0x2038A30 Offset: 0x2038A30 VA: 0x2038A30
		private bool EKAEAKACODC_CanRetry(LBHFILLFAGA _COJNCNGHIJC_Req)
		{
			return EAABKFGHKBG_TryCount != _COJNCNGHIJC_Req.EAABKFGHKBG_TryCount;
		}

		// // RVA: 0x2038A70 Offset: 0x2038A70 VA: 0x2038A70
		// private bool GCPOIANJEOC_IsCanceled(LBHFILLFAGA _COJNCNGHIJC_Req) { }

		// // RVA: 0x2038A9C Offset: 0x2038A9C VA: 0x2038A9C
		// private bool INODGGFPKOE_IsSuccess(LBHFILLFAGA _COJNCNGHIJC_Req) { }
	}
}
