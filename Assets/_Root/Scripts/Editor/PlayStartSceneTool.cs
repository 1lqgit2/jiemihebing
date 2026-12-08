#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 编辑器小工具：让 Play 时总是从 LoadingScene 开始（和真机构建的启动流程一致）。
// 直接打开 HomeScene / GameScene 按 Play 是不完整的：SoundController、PopupController、
// ResourcesController 等常驻单例都在 LoadingScene 里，缺了它们就会出现一堆空引用。
public static class PlayStartSceneTool
{
    private const string LoadingScenePath = "Assets/_Root/Scenes/LoadingScene.unity";
    private const string MenuPath = "工具/Play 从加载场景开始";

    [MenuItem(MenuPath, false, 100)]
    private static void Toggle()
    {
        var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(LoadingScenePath);
        if (asset == null)
        {
            Debug.LogError("[Play] 找不到 " + LoadingScenePath);
            return;
        }

        if (EditorSceneManager.playModeStartScene == asset)
        {
            EditorSceneManager.playModeStartScene = null;
            Debug.Log("[Play] 已取消：Play 时从当前打开的场景开始。");
        }
        else
        {
            EditorSceneManager.playModeStartScene = asset;
            Debug.Log("[Play] 已设置：不论当前打开哪个场景，Play 都从 LoadingScene 开始。");
        }
    }

    [MenuItem(MenuPath, true)]
    private static bool ToggleValidate()
    {
        var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(LoadingScenePath);
        Menu.SetChecked(MenuPath, EditorSceneManager.playModeStartScene == asset);
        return true;
    }

    // 第一次导入这个脚本时自动帮一次，之后尊重用户的选择（可以在菜单里取消勾选）。
    [InitializeOnLoadMethod]
    private static void AutoSetOnce()
    {
        const string key = "PlayStartSceneTool.AutoSet";
        if (EditorPrefs.GetBool(key, false)) return;
        EditorPrefs.SetBool(key, true);

        if (EditorSceneManager.playModeStartScene != null) return;

        var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(LoadingScenePath);
        if (asset == null) return;

        EditorSceneManager.playModeStartScene = asset;
        Debug.Log("[Play] 已自动设置：Play 从 LoadingScene 开始。若想从当前打开的场景开始，请在菜单「工具/Play 从加载场景开始」取消勾选。");
    }
}
#endif
