using System;

public abstract class IAdPlatform
{
    /* 调起侧边栏 */
    public abstract void NavigateToScene(Action onSuccess, Action<string> onFail);

    /* 激励视频广告 */
    public abstract void ShowRewardedVideoAd(string adId, Action onSuccess, Action<string> onFail);

    /* 插屏广告
     * 返回值：true 表示广告确实被拉起（随后会在关闭时回调 onClosed）；
     *        false 表示这次没播（未加载好 / 冷却中 / 平台不支持），调用方应立即走自己的后续逻辑，
     *        否则会卡住关卡结算流程。 */
    public abstract bool ShowInterstitialAd(string adId, Action onClosed = null);

    /** 游戏分享 */
    public abstract void ShareGame(Action<bool> callBack);
}
