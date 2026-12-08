using System;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// 广告总控。
/// 现在只对接抖音小游戏 TTSDK（经由 AdSDK/AdManager → TikTokPlatform），
/// 原来的 AdMob / AppLovin(MAX) / IronSource 三条链路已全部移除。
/// 对外接口保持原样，业务层（GameController / 各 Popup）不用改。
/// </summary>
public class AdController : Singleton<AdController>
{
    [NonSerialized] public bool JustShowReward = false;
    public bool inShowAds = false;

    /// <summary>
    /// 抖音的激励视频是「点击时按广告位拉取并弹出」，没有预加载完成的概念；
    /// 只要广告平台就绪，就认为可以点（否则 ButtonAd 会一直转圈并锁住按钮）。
    /// </summary>
    public bool IsRewardLoaded => AdManager.Instance != null;

    private bool isRewardEarned = false;
    private Action handleRewardAfterEarned;
    private Action handleInterAfterClosed;

    // AdManager 上没配广告位时的兜底（与 AdManager 内部默认值一致）
    private const string DefaultAppId = "";
    private const string DefaultVideoAdId = "f32bf9970ah83mq1kg";
    private const string DefaultInterAdId = "dk217ga5e5b48uo4gh";

    private bool inited = false;

    private bool isShowBanner
    {
        get
        {
            return !Data.IsRemovedAds && RemoteConfigController.Instance.isShowBanner;
        }
    }
    private bool isShowInter
    {
        get
        {
            bool canShowInter = Data.CurrentLevel >= RemoteConfigController.Instance.FirstOpenCountLevelWinTurnOnAds;

            return canShowInter &&
                    GameController.Instance.Root.GetTotalLevelWin() >= RemoteConfigController.Instance.CountLevelWinShowAds &&
                    GameController.Instance.Root.GetTotalTimesPlay() >= RemoteConfigController.Instance.InterstitalTimeLevelCompleted &&
                    !JustShowReward &&
                    !Data.IsRemovedAds;
        }
    }
    private bool isShowInter2
    {
        get
        {
            bool canShowInter = Data.CurrentLevel >= RemoteConfigController.Instance.FirstOpenCountLevelWinTurnOnAds;

            return canShowInter &&
                    GameController.Instance.Root.GetTotalLevelWin() >= RemoteConfigController.Instance.CountLevelWinShowAds &&
                    GameController.Instance.Root.GetTotalTimesLose() >= RemoteConfigController.Instance.InterstitalTimeOnLoseCompleted &&
                    !JustShowReward &&
                    !Data.IsRemovedAds;
        }
    }

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void Init()
    {
        if (inited)
        {
            return;
        }
        inited = true;

        EnsureAdManager();

        Request();
        HideBanner();
    }

    /// <summary>
    /// 保证场景里有一个可用的 AdManager。
    /// 抖音广告全部走 AdManager → TikTokPlatform，没有它就一条广告都放不出来；
    /// 而 AdManager 只在少数场景里手工摆放、容易漏，这里缺了就在运行时补一个。
    /// </summary>
    private AdManager EnsureAdManager()
    {
        var mgr = AdManager.Instance;
        if (mgr != null)
        {
            return mgr;
        }

        var go = new GameObject("AdManager");
        mgr = go.AddComponent<AdManager>();
        mgr.adPlatformType = AdPlatformType.TickTok;
        mgr.AppId = DefaultAppId;

        if (mgr.videoAdIdList == null || mgr.videoAdIdList.Count == 0)
        {
            mgr.videoAdIdList = new System.Collections.Generic.List<string> { DefaultVideoAdId };
        }
        if (mgr.interAdIdList == null || mgr.interAdIdList.Count == 0)
        {
            mgr.interAdIdList = new System.Collections.Generic.List<string> { DefaultInterAdId };
        }

        Debug.Log("[广告] 场景中没有 AdManager，已自动创建（抖音平台）");
        return mgr;
    }

    public void Request()
    {
        RequestBanner();
        RequestInterstitial();
        RequestRewarded();
    }

    /// <summary>抖音小游戏没有 banner 广告位，这里保留空实现避免业务层改动。</summary>
    public void RequestBanner()
    {
    }

    public void ShowBanner()
    {
    }

    public void HideBanner()
    {
    }

    /// <summary>抖音插屏是即点即播，无需预加载；这里只把「加载中」的 UI 解锁。</summary>
    public void RequestInterstitial()
    {
    }

    public void ShowInterstitial(Action action, bool isWin = true)
    {
        void Show()
        {
            bool check = false;
            if (isWin)
            {
                check = isShowInter;
            }
            else
            {
                check = isShowInter2;
            }

            if (!check)
            {
                action?.Invoke();
                return;
            }

            var mgr = EnsureAdManager();
            if (mgr == null)
            {
                action?.Invoke();
                return;
            }

            AnalyticController.ImpressAdInterstitial();

            handleInterAfterClosed = action;

            // 抖音侧有「启动 15s 内不播」「两次间隔 30s」等硬限制，没播出去就必须立刻放行后面的流程，
            // 否则关卡结算会停在这里。
            bool shown = mgr.ShowInterstitialAd(OnInterClosed);
            if (!shown)
            {
                handleInterAfterClosed = null;
                action?.Invoke();
                return;
            }

            GameController.Instance.Root.ResetTotalTimesPlay();
            GameController.Instance.Root.RestTotalTimesLose();
            GameController.Instance.Root.ResetTotalLevelWin();
            inShowAds = true;
        }

#if UNITY_EDITOR
        if (ResourcesController.Config.EnableAds)
        {
            Show();
        }
        else
        {
            action?.Invoke();
        }
#else
        if (ResourcesController.Config.EnableTest)
        {
            action?.Invoke();
        }
        else
        {
            Show();
        }
#endif
    }

    public void RequestRewarded()
    {
        // 抖音激励视频按需拉取，这里只需解锁等待中的按钮
        EventController.AdsRewardLoaded?.Invoke();
    }

    public void ShowRewardedAd(Action action)
    {
        void Show()
        {
            var mgr = EnsureAdManager();
            if (mgr == null)
            {
                Debug.LogError("[广告] AdManager 不可用，无法播放激励视频");
                return;
            }

            isRewardEarned = false;
            handleRewardAfterEarned = action;
            inShowAds = true;

            AnalyticController.ImpressAdReward();
            EventController.AdsRewardRequested?.Invoke();

            mgr.ShowRewardedVideoAd(
                () =>
                {
                    OnRewardEarned();
                    OnRewardClosed();
                },
                err =>
                {
                    // 没看完 / 加载失败：不发奖励，并清掉挂着的回调，避免下次广告成功后误触发上一次的奖励
                    inShowAds = false;
                    isRewardEarned = false;
                    handleRewardAfterEarned = null;
                    EventController.AdsRewardLoaded?.Invoke();
                    Debug.LogWarning($"[广告] 激励视频未完成：{err}");
                });
        }

#if UNITY_EDITOR
        if (ResourcesController.Config.EnableAds)
        {
            Show();
        }
        else
        {
            action?.Invoke();
        }
#else
        if (ResourcesController.Config.EnableTest)
        {
            action?.Invoke();
        }
        else
        {
            Show();
        }
#endif
    }

    public void OnInterClosed()
    {
        inShowAds = false;

        var cb = handleInterAfterClosed;
        handleInterAfterClosed = null;

        DOTween.Sequence().AppendInterval(.1f).AppendCallback(() => cb?.Invoke());
    }

    public void OnInterLoaded()
    {
    }

    public void OnRewardClosed()
    {
        inShowAds = false;
        EventController.AdsRewardLoaded?.Invoke();

        DOTween.Sequence().AppendInterval(.1f).AppendCallback(() =>
        {
            if (isRewardEarned)
            {
                isRewardEarned = false;
                var cb = handleRewardAfterEarned;
                handleRewardAfterEarned = null;
                cb?.Invoke();
            }
        });
    }

    public void OnRewardLoaded()
    {
        EventController.AdsRewardLoaded?.Invoke();
    }

    public void OnRewardEarned()
    {
        JustShowReward = true;
        isRewardEarned = true;

        ResourcesController.DailyQuest.IncreaseByType(DailyQuestType.WatchVideoReward);
    }
}
