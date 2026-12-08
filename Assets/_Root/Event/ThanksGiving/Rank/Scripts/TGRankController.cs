using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 感恩节活动排行榜。
/// 原实现依赖 PlayFab，PlayFab 已从工程移除，这里改为纯本地实现，不再联网。
/// 方法签名保持原样，调用点（TGPopup / TGButton / TGItem / PopupEventNoel / TGRankPopup）无需改动。
/// </summary>
public class TGRankController : Singleton<TGRankController>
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

    public void Show()
    {
        Debug.Log("[排行榜] PlayFab 已移除，感恩节排行榜暂未开放");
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

    /// <summary>
    /// 原来用于判断是否进前 100 发奖，现在没有服务端榜单，直接不发（不回调）。
    /// </summary>
    public void IsTop100(Action action)
    {
        Debug.Log("[排行榜] 无服务端榜单，前100奖励不发放");
    }
}
