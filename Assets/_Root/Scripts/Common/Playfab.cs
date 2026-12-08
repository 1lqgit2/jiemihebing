using System;

/// <summary>
/// 原 PlayFab 云存档 / 排行榜封装。
/// 工程改为抖音小游戏单平台，PlayFab SDK 已从工程移除。
///
/// 保留下面的常量是因为几个排行榜 Popup 里还在用它做「名次超出榜单」的判断，
/// 方法体则全部去掉（不再联网），排行榜入口已从界面上隐藏。
/// </summary>
public static class Playfab
{
    public const int MaxResultsCount = 100;
}
