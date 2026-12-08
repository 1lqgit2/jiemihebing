using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 世界排行榜。
/// 原实现依赖 PlayFab（登录 / 云存档 / 排行榜接口），PlayFab 已从工程移除，
/// 这里改成纯本地实现：不再联网、不产生请求，排行榜入口在界面上已隐藏。
/// 方法签名保持原样，调用点（HomeController / LeaderboardPopup / LeaderboardLoginPopup）无需改动。
/// </summary>
public class LeaderboardController : Singleton<LeaderboardController>
{
    private int startPosition = -1;

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void Reset(Action action = null)
    {
        startPosition = -1;
        LeaderboardData.UserInfos.Clear();
        GetUserInfoCurrent();
        action?.Invoke();
    }

    public void LoginFirst(Action action = null)
    {
        Reset(action);
    }

    public void Login(string userName, string countryCode, Action callbackResult = null, Action callbackError = null, Action callbackErrorNetwork = null)
    {
        // 没有服务端，登录直接视为成功，只把本地名字记下来
        if (!string.IsNullOrEmpty(userName))
        {
            LeaderboardData.UserInfoCurrent.Name = userName;
        }
        if (!string.IsNullOrEmpty(countryCode))
        {
            LeaderboardData.UserInfoCurrent.CountryCode = countryCode;
        }

        GetUserInfoCurrent();
        callbackResult?.Invoke();
    }

    public void GetUserInfoCurrent()
    {
        LeaderboardData.UserInfoCurrent.Index = Playfab.MaxResultsCount + 1;
    }

    public void GetUserInfoByDisplayName(string displayName)
    {
        if (string.IsNullOrEmpty(displayName))
        {
            return;
        }

        string[] split = displayName.Split('|');
        LeaderboardData.UserInfoCurrent.Name = split.Length > 0 ? split[0] : displayName;
        LeaderboardData.UserInfoCurrent.CountryCode = split.Length > 1 ? split[1] : "";
    }

    /// <summary>
    /// 排行榜入口已隐藏：点了只弹一句提示，不再打开榜单页。
    /// </summary>
    public void Show()
    {
        Debug.Log("[排行榜] PlayFab 已移除，排行榜暂未开放");
        PopupController.Instance.Show<NotificationPopup>("排行榜暂未开放");
    }

    public void GetMoreLeaderboard(Action action = null, bool needCleaer = true)
    {
        startPosition++;
        if (needCleaer)
        {
            LeaderboardData.UserInfos.Clear();
        }
        action?.Invoke();
    }

    public void UpdateScore(Action action = null)
    {
        action?.Invoke();
    }
}
