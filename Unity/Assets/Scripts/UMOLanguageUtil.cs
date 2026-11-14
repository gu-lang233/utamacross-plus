using UnityEngine;

// 语言判定工具：DatabaseTextConverter 在缺少语言包 DLC 时会把
// RuntimeSettings.Language 清空，这里做一层兜底，保证中文环境不会退回英文。
public static class UMOLanguageUtil
{
    public static string GetRawLanguage()
    {
        RuntimeSettings s = RuntimeSettings.CurrentSettings;
        string lang = s != null ? s.Language : null;
        if (string.IsNullOrEmpty(lang))
        {
            lang = UMO_PlayerPrefs.GetString("Language", "");
        }
        return lang ?? "";
    }

    public static bool IsChineseLanguage()
    {
        string lang = GetRawLanguage().Trim().ToLowerInvariant();
        if (lang.Length == 0)
        {
            return false;
        }
        return lang == "zh" || lang == "zn" || lang == "cn" || lang == "chinese"
            || lang == "zh_hans" || lang == "zh_cn" || lang == "zh_hant" || lang == "zh_tw"
            || lang.StartsWith("zh_") || lang.StartsWith("zh-");
    }
}
