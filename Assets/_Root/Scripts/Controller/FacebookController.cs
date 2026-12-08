using System;
using UnityEngine;

/// <summary>
/// 原 Facebook 登录/分享控制器。
/// 工程改为抖音小游戏单平台，Facebook SDK 已从工程移除。
///
/// 这里保留同名的属性和方法，让原有调用点（SettingPopup / SkinItem / LoadingController）
/// 继续能编译；实际行为是「从未登录、登录必然失败」，相关入口在界面上可以隐藏掉。
/// </summary>
public class FacebookController : Singleton<FacebookController>
{
    public Action onLoginComplete;
    public Action onLoginFaild;
    public Action onLogoutComplete;
    public Action onLoginError;

    public string UserId { get; set; }

    public string Token { get; set; }

    public bool IsInitialized => false;

    public bool IsLoggedIn => false;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        UserId = "";
        Token = "";
    }

    public void Login(
        Action onComplete = null,
        Action onFaild = null,
        Action onError = null)
    {
        Debug.LogWarning("[Facebook] SDK 已移除，登录不可用");
        onLoginError?.Invoke();
        onFaild?.Invoke();
    }

    public void Logout(
        Action onComplete = null)
    {
        Token = "";
        UserId = "";
        onLogoutComplete?.Invoke();
        onComplete?.Invoke();
    }
}
