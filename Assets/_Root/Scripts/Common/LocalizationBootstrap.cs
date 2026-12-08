using System.IO;
using System.Text;
using I2.Loc;
using UnityEngine;

[System.Serializable]
public class I2TermItem
{
    public string term;
    public string text;
}

[System.Serializable]
public class I2TermFile
{
    public I2TermItem[] items;
}

/// <summary>
/// 启动时确保 I2 语言源可用，并把语言强制为简体中文。
/// 优先使用 Resources/I2Languages.asset；若该资源缺失或为空（导入异常），
/// 则退回读取 Resources/i2_terms.json 在运行时构造语言源，保证界面不会停留在占位文案。
/// 自检结果写入 persistentDataPath/i2boot.log。
/// </summary>
public static class LocalizationBootstrap
{
    const string AssetName = "I2Languages";
    const string JsonName = "i2_terms";
    const string LangName = "Chinese (Simplified)";
    const string LangCode = "zh-CN";

    static readonly string LogPath = Path.Combine(Application.persistentDataPath, "i2boot.log");

    static void Log(string msg)
    {
        Debug.Log("[I2Boot] " + msg);
        try
        {
            var fi = new FileInfo(LogPath);
            if (fi.Exists && fi.Length > 64 * 1024)
                File.Delete(LogPath);
            File.AppendAllText(LogPath, msg + "\n", Encoding.UTF8);
        }
        catch
        {
            // 写日志失败不影响运行
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        try
        {
            BootInternal();
        }
        catch (System.Exception e)
        {
            Log("EXCEPTION: " + e);
        }
    }

    static void BootInternal()
    {
        Log("==== boot " + System.DateTime.Now.ToString("HH:mm:ss") + " ====");

        LanguageSourceData source = null;

        var asset = Resources.Load<LanguageSourceAsset>(AssetName);
        Log("Resources.Load<LanguageSourceAsset>(\"" + AssetName + "\") = " + (asset == null ? "NULL" : asset.name));

        if (asset != null && asset.mSource != null)
        {
            var s = asset.mSource;
            Log("asset terms=" + s.mTerms.Count + " langs=" + s.mLanguages.Count + " " + LangNames(s));
            if (s.mTerms.Count > 0 && s.mLanguages.Count > 0)
                source = s;
        }

        if (source == null)
        {
            source = BuildFromJson();
            if (source != null)
                Log("fallback: built source from " + JsonName + ".json, terms=" + source.mTerms.Count);
        }

        if (source == null)
        {
            Log("ERROR: no usable language source");
            return;
        }

        if (!LocalizationManager.Sources.Contains(source))
        {
            source.mIsGlobalSource = true;
            if (asset != null && asset.mSource == source)
                source.owner = asset;
            LocalizationManager.AddSource(source);
            Log("AddSource done");
        }

        LocalizationManager.InitializeIfNeeded();
        Log("sources=" + LocalizationManager.Sources.Count + " " + LangNames(source));

        LocalizationManager.SetLanguageAndCode(LangName, LangCode, true, true);
        Log("current='" + LocalizationManager.CurrentLanguage + "' code='" + LocalizationManager.CurrentLanguageCode + "'");

        Log("t(Setting_txtTitle)='" + LocalizationManager.GetTranslation("Setting_txtTitle") + "'");
        Log("t(Home_txtCastle)='" + LocalizationManager.GetTranslation("Home_txtCastle") + "'");
        Log("log=" + LogPath);
    }

    static LanguageSourceData BuildFromJson()
    {
        var ta = Resources.Load<TextAsset>(JsonName);
        if (ta == null)
        {
            Log("Resources.Load<TextAsset>(\"" + JsonName + "\") = NULL");
            return null;
        }

        I2TermFile file;
        try
        {
            file = JsonUtility.FromJson<I2TermFile>(ta.text);
        }
        catch (System.Exception e)
        {
            Log("json parse failed: " + e.Message);
            return null;
        }

        if (file == null || file.items == null || file.items.Length == 0)
        {
            Log("json has no items");
            return null;
        }

        var src = new LanguageSourceData();
        src.mLanguages.Add(new LanguageData { Name = LangName, Code = LangCode, Flags = 0 });

        for (int i = 0; i < file.items.Length; ++i)
        {
            var it = file.items[i];
            if (it == null || string.IsNullOrEmpty(it.term))
                continue;

            var td = new TermData
            {
                Term = it.term,
                TermType = eTermType.Text,
                Languages = new[] { it.text, it.text, it.text, it.text },
                Flags = new byte[] { 0, 0, 0, 0 }
            };
            src.mTerms.Add(td);
        }

        return src.mTerms.Count > 0 ? src : null;
    }

    static string LangNames(LanguageSourceData src)
    {
        if (src == null || src.mLanguages == null)
            return "langs: -";

        var sb = new StringBuilder("langs:");
        for (int i = 0; i < src.mLanguages.Count; ++i)
            sb.Append(' ').Append(src.mLanguages[i] == null ? "null" : src.mLanguages[i].Name);
        return sb.ToString();
    }
}
