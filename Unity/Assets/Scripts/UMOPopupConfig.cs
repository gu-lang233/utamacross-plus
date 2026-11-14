using System;
using System.Linq;
using UdonLib;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XeApp.Game.Common;
using XeApp.Game.Menu;

public class UMOPopupConfig : UIBehaviour, IPopupContent
{
	public Transform Parent { get; private set; } // 0xC

    /*public UMO_ToggleButtonGroup CanSkipSongs;
    public UMO_ToggleButtonGroup InvincibleMode;
    public UMO_ToggleButtonGroup ForcePerfect;
    public UMO_ToggleButtonGroup DisableNoteSound;
    public UMO_ToggleButtonGroup DisableWatermark;
    public UMO_ToggleButtonGroup MinigameAutoPlay;
    public UMO_ToggleButtonGroup ForceIntegrityCheck;
    public UMO_ToggleButtonGroup DisplayItemId;
    public UMO_ToggleButtonGroup EnableInfoLog;
    public UMO_ToggleButtonGroup EnableErrorLog;*/
    
    [SerializeField]
	private GameObject ToggleButtonPrefab;
    [SerializeField]
	private GameObject _3ChoicesPrefab;
    [SerializeField]
    private GameObject ButtonPrefab;

    // 汉化：界面语言为中文时显示中文，其余语言保持英文。
    private static bool UseChinese { get { return UMOLanguageUtil.IsChineseLanguage(); } }
    private static string L(string en, string zh) { return UseChinese ? zh : en; }

    public void Initialize(PopupSetting setting, Vector2 size, PopupWindowControl control)
    {
        Parent = setting.m_parent;

        while(transform.childCount > 0)
        {
            Transform t = transform.GetChild(0);
            t.SetParent(null);
            Destroy(t.gameObject);
        }

        float y = -10;

        AddToggleButton(ref y, L("Graphics : high quality rendering", "画质：高质量渲染"), () =>
        {
            return RuntimeSettings.CurrentSettings.HighQualityRendering;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.HighQualityRendering = b;
            XeApp.Core.AppQualitySetting.ApplyVisualEnhancements();
        });
        AddToggleButton(ref y, L("Graphics : force high quality diva physics", "画质：强制高质量 Diva 物理"), () =>
        {
            return RuntimeSettings.CurrentSettings.HighQualityDivaPhysics;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.HighQualityDivaPhysics = b;
        });
        AddToggleButton(ref y, L("Graphics : stage light boost", "画质：舞台灯光增强"), () =>
        {
            return RuntimeSettings.CurrentSettings.StageLightBoost;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.StageLightBoost = b;
        });
        AddToggleButton(ref y, L("Graphics : live near clip 0.3", "画质：Live 近裁剪 0.3"), () =>
        {
            return RuntimeSettings.CurrentSettings.HighNearClip;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.HighNearClip = b;
        });
        AddCycleButton(ref y, () => L("Frame rate limit : ", "帧率上限：") + RuntimeSettings.CurrentSettings.FpsLimit + " fps", L("Change", "更改"), RuntimeSettings.FpsLimitValues, () =>
        {
            return RuntimeSettings.CurrentSettings.FpsLimit;
        }, (int v) =>
        {
            RuntimeSettings.CurrentSettings.FpsLimit = v;
        });
        AddCycleButton(ref y, () => L("File loader : concurrent requests : ", "文件加载：并发请求数：") + RuntimeSettings.CurrentSettings.LoadConcurrency, L("Change", "更改"), RuntimeSettings.LoadConcurrencyValues, () =>
        {
            return RuntimeSettings.CurrentSettings.LoadConcurrency;
        }, (int v) =>
        {
            RuntimeSettings.CurrentSettings.LoadConcurrency = v;
        });
        AddCycleButton(ref y, () => L("File loader : memory budget : ", "文件加载：内存预算：") + RuntimeSettings.CurrentSettings.LoadMemoryBudgetMB + " MB", L("Change", "更改"), RuntimeSettings.LoadMemoryBudgetValues, () =>
        {
            return RuntimeSettings.CurrentSettings.LoadMemoryBudgetMB;
        }, (int v) =>
        {
            RuntimeSettings.CurrentSettings.LoadMemoryBudgetMB = v;
        });
        AddToggleButton(ref y, L("Load profiling (log on loader drain)", "加载分析（加载完成后输出日志）"), () =>
        {
            return RuntimeSettings.CurrentSettings.LoadProfiling;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.LoadProfiling = b;
        });
        AddToggleButton(ref y, L("Loading boost (unlock fps while loading)", "加载加速（加载时解除帧率限制）"), () =>
        {
            return RuntimeSettings.CurrentSettings.LoadBoost;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.LoadBoost = b;
        });
        AddToggleButton(ref y, L("Keep menu icons across scenes", "跨场景保留菜单图标"), () =>
        {
            return RuntimeSettings.CurrentSettings.KeepMenuIcons;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.KeepMenuIcons = b;
        });
        // 分割线以上是本项目新增的选项，以下是原版调试选项。
        AddDivider(ref y);

        AddToggleButton(ref y, L("Can skip unplayed song", "允许跳过未游玩歌曲"), () =>
        {
            return RuntimeSettings.CurrentSettings.CanSkipUnplayedSongs;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.CanSkipUnplayedSongs = b;
        });
        
        AddToggleButton(ref y, L("Live : Invincible mode", "Live：无敌模式"), () =>
        {
            return RuntimeSettings.CurrentSettings.IsInvincibleCheat;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.IsInvincibleCheat = b;
        });
        
        AddToggleButton(ref y, L("Live : Force perfect", "Live：强制 Perfect"), () =>
        {
            return RuntimeSettings.CurrentSettings.ForcePerfectNote;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.ForcePerfectNote = b;
        });
        
        AddToggleButton(ref y, L("Live : Disable prism diva unique check", "Live：禁用 Prism Diva 唯一性检查"), () =>
        {
            return RuntimeSettings.CurrentSettings.DisablePrismDivaUniqueCheck;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.DisablePrismDivaUniqueCheck = b;
        });
        
        AddToggleButton(ref y, L("SLive : Disable note sound", "SLive：关闭音符音效"), () =>
        {
            return RuntimeSettings.CurrentSettings.DisableNoteSound;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.DisableNoteSound = b;
        });
        
        AddToggleButton(ref y, L("SLive : Disable watermark", "SLive：关闭水印"), () =>
        {
            return RuntimeSettings.CurrentSettings.DisableWatermark;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.DisableWatermark = b;
        });
        
        AddToggleButton(ref y, L("April fool minigame : Autoplay", "愚人节小游戏：自动游玩"), () =>
        {
            return RuntimeSettings.CurrentSettings.MinigameAutoPlay;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.MinigameAutoPlay = b;
        });
        AddToggleButton(ref y, L("Shop : Unloc max buy limit", "商店：解除购买上限"), () =>
        {
            return RuntimeSettings.CurrentSettings.RemoveShopLimit;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.RemoveShopLimit = b;
        });
        AddToggleButton(ref y, L("Shop : Remove crystal limit", "商店：解除水晶限制"), () =>
        {
            return RuntimeSettings.CurrentSettings.RemoveCrystalLimit;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.RemoveCrystalLimit = b;
        });

        AddToggleButton(ref y, L("VOP : Remove max fast completion limit", "VOP：解除最快通关限制"), () =>
        {
            return RuntimeSettings.CurrentSettings.DisableMaxVopFastCompletionLimit;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.DisableMaxVopFastCompletionLimit = b;
        });
        
        AddToggleButton(ref y, L("Diva : Disable head rotation in costume viewer", "Diva：服装查看器禁用头部旋转"), () =>
        {
            return RuntimeSettings.CurrentSettings.DisableHeadRotation;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.DisableHeadRotation = b;
        });
        
        Add3ChoicePrefab(ref y, L("Music name display type", "歌名显示方式"), new string[] { L("Kanji", "汉字"), L("Romaji", "罗马音"), L("Translated", "译文") }, () =>
        {
            return RuntimeSettings.CurrentSettings.MusicFirstDisplayType;
        }, (int b) =>
        {
            RuntimeSettings.CurrentSettings.MusicFirstDisplayType = b;
        });
        
        AddToggleButton(ref y, L("Enable second music name display", "启用第二歌名显示"), () =>
        {
            return RuntimeSettings.CurrentSettings.EnableMusicSecondDisplay;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.EnableMusicSecondDisplay = b;
        });
        
        Add3ChoicePrefab(ref y, L("Second music name display type", "第二歌名显示方式"), new string[] { L("Kanji", "汉字"), L("Romaji", "罗马音"), L("Translated", "译文") }, () =>
        {
            return RuntimeSettings.CurrentSettings.MusicSecondDisplayType;
        }, (int b) =>
        {
            RuntimeSettings.CurrentSettings.MusicSecondDisplayType = b;
        });
        
        AddToggleButton(ref y, L("Enable third music name display", "启用第三歌名显示"), () =>
        {
            return RuntimeSettings.CurrentSettings.EnableMusicThirdDisplay;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.EnableMusicThirdDisplay = b;
        });
        
        Add3ChoicePrefab(ref y, L("Third music name display type", "第三歌名显示方式"), new string[] { L("Kanji", "汉字"), L("Romaji", "罗马音"), L("Translated", "译文") }, () =>
        {
            return RuntimeSettings.CurrentSettings.MusicThirdDisplayType;
        }, (int b) =>
        {
            RuntimeSettings.CurrentSettings.MusicThirdDisplayType = b;
        });
        
        AddToggleButton(ref y, L("Data : Force integrity check on next launch", "数据：下次启动强制完整性检查"), () =>
        {
            return KEHOJEJMGLJ_NetInstallManager.FJDOHLADGFI;
        }, (bool b) =>
        {
            KEHOJEJMGLJ_NetInstallManager.FJDOHLADGFI = b;
        });

        AddToggleButton(ref y, L("Login Bonus : Repeat every year", "登录奖励：每年重复"), () =>
        {
            return RuntimeSettings.CurrentSettings.ReapeatLoginBonusEveryYear;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.ReapeatLoginBonusEveryYear = b;
        });
        
        AddToggleButton(ref y, L("Debug : Display item id in name", "调试：在名字中显示物品 ID"), () =>
        {
            return RuntimeSettings.CurrentSettings.DisplayIdInName;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.DisplayIdInName = b;
        });
        
        AddToggleButton(ref y, L("Debug : Enable info log", "调试：启用信息日志"), () =>
        {
            return RuntimeSettings.CurrentSettings.EnableInfoLog;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.EnableInfoLog = b;
        });
        
        AddToggleButton(ref y, L("Debug : Enable error log", "调试：启用错误日志"), () =>
        {
            return RuntimeSettings.CurrentSettings.EnableErrorLog;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.EnableErrorLog = b;
        });
        AddButton(ref y, L("Debug : Save previous session log file", "调试：保存上次会话日志"), L("Download", "下载"), () =>
        {
            #if UNITY_ANDROID
            AndroidUtils.OnShare2(Application.persistentDataPath + "/Log_prev.txt", "Download log", "", "application/octet-stream");
            #else
            Application.OpenURL(Application.persistentDataPath);
            #endif
        });
        AddToggleButton(ref y, L("Debug : Dump string used info in log (for translation)", "调试：把用到的文本写进日志（翻译用）"), () =>
        {
            return RuntimeSettings.CurrentSettings.DumpStringUsed;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.DumpStringUsed = b;
        });
        AddToggleButton(ref y, L("Debug : Show string key instead of real text (for translation)", "调试：显示文本 key 而非正文（翻译用）"), () =>
        {
            return RuntimeSettings.CurrentSettings.ShowStringUsed;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.ShowStringUsed = b;
        });
        AddToggleButton(ref y, L("Debug : Use local translation file", "调试：使用本地翻译文件"), () =>
        {
            return RuntimeSettings.CurrentSettings.UseTmpLocalizationFiles;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.UseTmpLocalizationFiles = b;
        });
        AddToggleButton(ref y, L("Debug : Normal Priority for Worker Thread\n(Require game restart)", "调试：工作线程普通优先级\n（需重启游戏）"), () =>
        {
            return RuntimeSettings.CurrentSettings.WorkerThreadPriorityNormal;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.WorkerThreadPriorityNormal = b;
        });
        AddToggleButton(ref y, L("Debug : Use Coroutine for Worker Thread\n(Require game restart)", "调试：工作线程改用协程\n（需重启游戏）"), () =>
        {
            return RuntimeSettings.CurrentSettings.WorkerThreadUseCoroutine;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.WorkerThreadUseCoroutine = b;
        });
        AddToggleButton(ref y, L("Debug : Use chinese font", "调试：使用中文字体"), () =>
        {
            return RuntimeSettings.CurrentSettings.UseChineseFont;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.UseChineseFont = b;
        });
        
        AddToggleButton(ref y, L("Debug : Enable AR Debug info", "调试：启用 AR 调试信息"), () =>
        {
            return RuntimeSettings.CurrentSettings.EnableARDebugInfo;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.EnableARDebugInfo = b;
        });
        
        #if UNITY_ANDROID
        AddToggleButton(ref y, L("Debug : Disable Cryware low latency", "调试：关闭 CriWare 低延迟"), () =>
        {
            return RuntimeSettings.CurrentSettings.DisableCrywareLowLatency;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.DisableCrywareLowLatency = b;
        });
        #endif
        #if UNITY_EDITOR
        AddToggleButton(ref y, L("Use touch screen", "使用触摸屏"), () =>
        {
            return RuntimeSettings.CurrentSettings.UseTouchScreen;
        }, (bool b) =>
        {
            RuntimeSettings.CurrentSettings.UseTouchScreen = b;
        });
        #endif
        GetComponent<RectTransform>().sizeDelta = new Vector2(GetComponent<RectTransform>().sizeDelta.x, -y);
        gameObject.SetActive(true);
    }

    public void Save()
    {
        {
            UMO_ToggleButtonGroup[] btns = GetComponentsInChildren<UMO_ToggleButtonGroup>();
            for(int i = 0; i < btns.Length; i++)
            {
                btns[i].Save();
            }
        }
        {
            UMO_ToggleSelectGroup[] btns = GetComponentsInChildren<UMO_ToggleSelectGroup>();
            for(int i = 0; i < btns.Length; i++)
            {
                btns[i].Save();
            }
        }
        RuntimeSettings.CurrentSettings.Save();
    }

    void AddToggleButton(ref float y, string txt, Func<bool> isOnCallback, Action<bool> setOnCallback)
    {
        GameObject g = Instantiate(ToggleButtonPrefab);
        UMO_ToggleButtonGroup toggle = g.GetComponentInChildren<UMO_ToggleButtonGroup>();
        g.transform.SetParent(transform, false);
        y -= 52;
        (g.transform as RectTransform).anchoredPosition = new Vector2(71, y);
        y -= 10;
        toggle.IsOnCallback = isOnCallback;
        toggle.SetOnCallback = setOnCallback;
        Text text = g.GetComponentInChildren<Text>();
        text.text = txt;
        toggle.Init();
    }

    // 分类分隔线：一条 2px 的横线，左右各留 20px。
    void AddDivider(ref float y)
    {
        GameObject g = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        g.transform.SetParent(transform, false);
        RectTransform rt = g.transform as RectTransform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 1);
        rt.sizeDelta = new Vector2(-40, 8);
        y -= 24;
        rt.anchoredPosition = new Vector2(0, y);
        y -= 24;
        Image img = g.GetComponent<Image>();
        img.color = new Color(0, 0, 0, 0.55f);
        img.raycastTarget = false;
    }

    void AddButton(ref float y, string txt, string buttonTxt, Action onClick)
    {
        GameObject g = Instantiate(ButtonPrefab);
        g.transform.SetParent(transform, false);
        y -= 52;
        (g.transform as RectTransform).anchoredPosition = new Vector2(71, y);
        y -= 10;
        Button btn = g.GetComponentInChildren<Button>();
        btn.onClick.AddListener(() =>
        {
            onClick();
        });
        Text[] txts = g.GetComponentsInChildren<Text>(true);
        txts.Where((Text _) => { return _.name == "txt"; }).First().text = txt;
        txts.Where((Text _) => { return _.name == "font_01 (1)"; }).First().text = buttonTxt;
    }

    // 选项多于 3 个时用的循环按钮：点一次换下一个值，改完立即生效并刷新标题。
    void AddCycleButton(ref float y, Func<string> labelProvider, string buttonTxt, int[] values, Func<int> getSelectedCallback, Action<int> setSelectedCallback)
    {
        GameObject g = Instantiate(ButtonPrefab);
        g.transform.SetParent(transform, false);
        y -= 52;
        (g.transform as RectTransform).anchoredPosition = new Vector2(71, y);
        y -= 10;
        Text[] txts = g.GetComponentsInChildren<Text>(true);
        Text label = txts.Where((Text _) => { return _.name == "txt"; }).First();
        Text buttonLabel = txts.Where((Text _) => { return _.name == "font_01 (1)"; }).First();
        label.text = labelProvider();
        buttonLabel.text = buttonTxt;
        Button btn = g.GetComponentInChildren<Button>();
        btn.onClick.AddListener(() =>
        {
            int idx = Array.IndexOf(values, getSelectedCallback());
            idx = idx < 0 ? 0 : (idx + 1) % values.Length;
            setSelectedCallback(values[idx]);
            label.text = labelProvider();
            RuntimeSettings.CurrentSettings.ApplyFpsLimitNow();
        });
    }

    void Add3ChoicePrefab(ref float y, string txt, string[] choicesTxt, Func<int> getSelectedCallback, Action<int> setSelectedCallback)
    {
        GameObject g = Instantiate(_3ChoicesPrefab);
        UMO_ToggleSelectGroup toggle = g.GetComponentInChildren<UMO_ToggleSelectGroup>();
        g.transform.SetParent(transform, false);
        y -= 42;
        (g.transform as RectTransform).anchoredPosition = new Vector2(71, y);
        y -= 90;
        toggle.GetSelectedCallback = getSelectedCallback;
        toggle.SetSelectedCallback = setSelectedCallback;
        Text text = g.transform.Find("Title").GetComponent<Text>();
        text.text = txt;
        for(int i = 0; i < 3; i++)
        {
            Text textButton = g.transform.Find("ToggleButton(Clone)/Title" + new string[]{ "A", "B", "C" }[i]).GetComponent<Text>();
            textButton.text = choicesTxt[i];
        }
        toggle.Init();
    }

    public bool IsScrollable()
    {
        return true;
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public bool IsReady()
    {
        return true;
    }

    public void CallOpenEnd()
    {
        return;
    }
}