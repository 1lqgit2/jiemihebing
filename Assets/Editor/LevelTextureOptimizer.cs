using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

/// <summary>
/// 包体压缩 B 方案：砍关卡 + 纹理上限 512。
/// 只从 Addressables 包中移除关卡条目，不删除源 Prefab，可随时恢复。
/// </summary>
public static class LevelTextureOptimizer
{
    public const int KeepLevels = 60;
    public const int MaxTexSize = 512;

    const string ConfigPath = "Assets/_Root/Resources/ConfigResources.asset";
    const string LevelsGroupName = "Levels";

    [MenuItem("Tools/跃障勇闯深关/③ 砍关卡+纹理512（一键）", false, 30)]
    public static void RunAll()
    {
        if (!EditorUtility.DisplayDialog("包体优化 B 方案",
                $"1) Levels 组仅保留 Level1 ~ Level{KeepLevels}，其余从包中移除（源 Prefab 不删）\n" +
                $"2) ConfigResources.MaxLevelCanReach 改为 {KeepLevels}\n" +
                $"3) 所有 maxTextureSize > {MaxTexSize} 的纹理压到 {MaxTexSize}\n\n" +
                "完成后请执行菜单 ① 构建 Addressables 内容，再用 TTSDK 打包。",
                "开始", "取消"))
            return;

        BackupConfigs();
        int removed = TrimLevels(KeepLevels);
        ClampConfig(KeepLevels);
        int tex = ClampTextures(MaxTexSize);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[包体优化] 关卡条目移除 {removed} 个，纹理调整 {tex} 张。下一步：① 构建 Addressables 内容 → TTSDK 打包");
        EditorUtility.DisplayDialog("完成",
            $"关卡条目移除 {removed} 个\n纹理调整 {tex} 张\n\n下一步：\n① 构建 Addressables 内容\n② TTSDK 打包 WebGL", "好");
    }

    [MenuItem("Tools/跃障勇闯深关/③-1 仅砍关卡", false, 31)]
    public static void RunLevelsOnly()
    {
        BackupConfigs();
        int removed = TrimLevels(KeepLevels);
        ClampConfig(KeepLevels);
        AssetDatabase.SaveAssets();
        Debug.Log($"[包体优化] 仅砍关卡：移除 {removed} 个条目，上限改为 {KeepLevels}");
    }

    [MenuItem("Tools/跃障勇闯深关/③-2 仅压纹理512", false, 32)]
    public static void RunTexturesOnly()
    {
        int tex = ClampTextures(MaxTexSize);
        AssetDatabase.SaveAssets();
        Debug.Log($"[包体优化] 仅压纹理：调整 {tex} 张到 {MaxTexSize}");
    }

    static void BackupConfigs()
    {
        string dir = "D:/Unity/optimize_backup_" + DateTime.Now.ToString("MMdd_HHmmss");
        Directory.CreateDirectory(dir);
        try
        {
            File.Copy("Assets/AddressableAssetsData/AssetGroups/Levels.asset",
                Path.Combine(dir, "Levels.asset"), true);
            if (File.Exists(ConfigPath))
                File.Copy(ConfigPath, Path.Combine(dir, "ConfigResources.asset"), true);
            Debug.Log($"[包体优化] 配置备份 -> {dir}");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[包体优化] 备份失败（继续执行）：{e.Message}");
        }
    }

    static int TrimLevels(int keep)
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("[包体优化] 找不到 Addressables 设置");
            return 0;
        }

        var group = settings.FindGroup(LevelsGroupName);
        if (group == null)
        {
            Debug.LogError($"[包体优化] 找不到分组 {LevelsGroupName}");
            return 0;
        }

        var toRemove = new List<AddressableAssetEntry>();
        foreach (var entry in group.entries.ToList())
        {
            var m = Regex.Match(entry.address ?? "", @"^Level(\d+)$");
            if (m.Success && int.Parse(m.Groups[1].Value) > keep)
                toRemove.Add(entry);
        }

        foreach (var e in toRemove)
            group.RemoveAssetEntry(e);

        settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryRemoved, null, true);
        Debug.Log($"[包体优化] Levels 组原 {group.entries.Count + toRemove.Count} 条，移除 {toRemove.Count} 条，剩余 {group.entries.Count} 条");
        return toRemove.Count;
    }

    static void ClampConfig(int keep)
    {
        var cfg = AssetDatabase.LoadAssetAtPath<ConfigResources>(ConfigPath);
        if (cfg == null)
        {
            Debug.LogError($"[包体优化] 找不到 {ConfigPath}");
            return;
        }

        cfg.MaxLevelCanReach = keep;
        cfg.MaxLevelWithOutTutorial = keep;
        EditorUtility.SetDirty(cfg);
        Debug.Log($"[包体优化] ConfigResources: MaxLevelCanReach={keep}, MaxLevelWithOutTutorial={keep}");
    }

    static int ClampTextures(int max)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" });
        var targets = new List<TextureImporter>();
        foreach (var g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/")) continue;
            if (path.Contains("IngameDebugConsole")) continue; // 调试面板资源不压
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null && ti.maxTextureSize > max)
                targets.Add(ti);
        }

        int done = 0;
        try
        {
            for (int i = 0; i < targets.Count; i++)
            {
                var ti = targets[i];
                EditorUtility.DisplayProgressBar("压缩纹理", $"{ti.assetPath}  ({i + 1}/{targets.Count})",
                    (float)i / Mathf.Max(1, targets.Count));
                ti.maxTextureSize = max;
                ti.SaveAndReimport();
                done++;
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        Debug.Log($"[包体优化] 纹理压到 {max}：共 {done} 张");
        return done;
    }

    // ---------------- 只读体检，不改东西 ----------------

    [MenuItem("Tools/跃障勇闯深关/④ 包体体检（只读）", false, 40)]
    public static void Report()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== 包体体检 ===");

        var settings = AddressableAssetSettingsDefaultObject.Settings;
        var group = settings != null ? settings.FindGroup(LevelsGroupName) : null;
        if (group != null)
            sb.AppendLine($"Levels 组条目: {group.entries.Count}");

        var cfg = AssetDatabase.LoadAssetAtPath<ConfigResources>(ConfigPath);
        if (cfg != null)
            sb.AppendLine($"MaxLevelCanReach: {cfg.MaxLevelCanReach} / MaxLevelWithOutTutorial: {cfg.MaxLevelWithOutTutorial}");

        int over = 0, total = 0;
        long bigPixels = 0;
        foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/")) continue;
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;
            total++;
            if (ti.maxTextureSize > MaxTexSize) over++;
        }
        sb.AppendLine($"纹理总数: {total}，maxTextureSize > {MaxTexSize}: {over}");

        string outDir = "tt-minigame";
        if (Directory.Exists(outDir))
        {
            foreach (var d in new[] { "StreamingAssets", "data-package", "wasmcode", "" })
            {
                string p = string.IsNullOrEmpty(d) ? outDir : Path.Combine(outDir, d);
                long size = DirSize(p);
                sb.AppendLine($"{(string.IsNullOrEmpty(d) ? "主包其余" : d)}: {size / 1048576.0:F2} MB");
            }
            sb.AppendLine($"tt-minigame 合计: {DirSize(outDir) / 1048576.0:F2} MB");
        }

        Debug.Log(sb.ToString());
        File.WriteAllText("optimize_report.txt", sb.ToString());
    }

    static long DirSize(string dir)
    {
        if (!Directory.Exists(dir)) return 0;
        long sum = 0;
        foreach (var f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
        {
            if (f.EndsWith(".meta")) continue;
            try { sum += new FileInfo(f).Length; } catch { }
        }
        return sum;
    }
}
