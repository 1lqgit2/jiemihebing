using UnityEngine;

/// <summary>
/// 原来这里是 Google AdMob 控制器。
/// 工程已改为抖音小游戏单平台（广告统一走 AdSDK/AdController → AdManager → TikTokPlatform），
/// AdMob SDK 已从工程移除。
///
/// 这个空壳保留下来只是为了 LoadingScene 里挂着的同名组件不变成 Missing Script；
/// 等你在 LoadingScene 上把该组件移除后，本脚本连同 .meta 可以一起删掉。
/// </summary>
public class AdMobController : MonoBehaviour
{
}
