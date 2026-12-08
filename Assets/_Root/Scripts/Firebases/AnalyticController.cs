
public static class AnalyticController
{
    public class Parameter
    {
        public Parameter(string name, object value) { }
    }

    public static void StartLevel()
    {
        LogEvent(Constants.LEVEL_STARTED, new Parameter[] {
            new Parameter(Constants.LEVEL_INDEX_NAME, $"Level_index-{Data.CurrentLevel}_name-{GameController.Instance.Root.LevelMap.gameObject.name}")
        });
    }

    public static void CompleteLevel()
    {
        LogEvent(Constants.LEVEL_COMPLETED, new Parameter[] {
            new Parameter(Constants.LEVEL_INDEX_NAME, $"Level_index-{Data.CurrentLevel}_name-{GameController.Instance.Root.LevelMap.gameObject.name}")
        });
    }

    public static void FailLevel()
    {
        LogEvent(Constants.LEVEL_FAILED, new Parameter[] {
            new Parameter(Constants.LEVEL_INDEX_NAME, $"Level_index-{Data.CurrentLevel}_name-{GameController.Instance.Root.LevelMap.gameObject.name}")
        });
    }

    public static void ImpressAdReward()
    {
        LogEvent(Constants.AD_REWARD_IMPRESSION, new Parameter[] { });
    }

    public static void RequestAdReward()
    {
        LogEvent(Constants.AD_REWARD_REQUEST, new Parameter[] { });
    }

    public static void ImpressAdInterstitial()
    {
        LogEvent(Constants.AD_INTERSTITIAL_IMPRESSION, new Parameter[] { });
    }

    public static void RequestAdInterstitial()
    {
        LogEvent(Constants.AD_INTERSTITIAL_REQUEST, new Parameter[] { });
    }

    public static void UnlockSkinVideo()
    {
        LogEvent(Constants.UNLOCK_SKIN_VIDEO, new Parameter[] { });
    }

    public static void UnlockSkinCoins()
    {
        LogEvent(Constants.UNLOCK_SKIN_COINS, new Parameter[] { });
    }

    public static void UnlockSkinFacebook()
    {
        LogEvent(Constants.UNLOCK_SKIN_FACEBOOK, new Parameter[] { });
    }

    public static void BuildCastle()
    {
        LogEvent(Constants.BUILD_CASTLE, new Parameter[] { });
    }

    public static void SkipLevel()
    {
        LogEvent(Constants.SKIP_LEVEL, new Parameter[] { });
    }

    public static void ClickDailyQuestButton()
    {
        LogEvent(Constants.CLICK_DAILY_QUEST_BUTTON, new Parameter[] { });
    }

    public static void ClaimDailyQuest()
    {
        LogEvent(Constants.CLAIM_DAILY_QUEST, new Parameter[] { });
    }

    public static void StartLevel1Funnel()
    {
        LogEvent(Constants.START_LEVEL_1_FUNNEL, new Parameter[] { });
    }

    public static void CompleteLevel1Funnel()
    {
        LogEvent(Constants.COMPLETE_LEVEL_1_FUNNEL, new Parameter[] { });
    }

    public static void StartLevel8Funnel()
    {
        LogEvent(Constants.START_LEVEL_8_FUNNEL, new Parameter[] { });
    }

    public static void ClickRankButton()
    {
        LogEvent(Constants.CLICK_RANK_BUTTON, new Parameter[] { });
    }

    public static void ClickDailyReward()
    {
        LogEvent(Constants.CLICK_DAILY_REWARD, new Parameter[] { });
    }

    public static void Level1StartFunnel()
    {
        LogEvent(Constants.LEVEL_1_START_FUNNEL, new Parameter[] { });
    }

    public static void Level1CompleteFunnel()
    {
        LogEvent(Constants.LEVEL_1_COMPLETE_FUNNEL, new Parameter[] { });
    }

    public static void BuildFirstKingdomItem()
    {
        LogEvent(Constants.BUILD_FIRST_KINGDOM_ITEM, new Parameter[] { });
    }

    public static void Level10StartFunnel()
    {
        LogEvent(Constants.LEVEL_10_START_FUNNEL, new Parameter[] { });
    }

    public static void Level10CompleteFunnel()
    {
        LogEvent(Constants.LEVEL_10_COMPLETE_FUNNEL, new Parameter[] { });
    }

    public static void ClaimFirstDailyQuest()
    {
        LogEvent(Constants.CLAIM_FIRST_DAILY_QUEST, new Parameter[] { });
    }

    public static void Level20StartFunnel()
    {
        LogEvent(Constants.LEVEL_20_START_FUNNEL, new Parameter[] { });
    }

    public static void Level20CompleteFunnel()
    {
        LogEvent(Constants.LEVEL_20_COMPLETE_FUNNEL, new Parameter[] { });
    }

    public static void Level15StartFunnel()
    {
        LogEvent(Constants.LEVEL_15_START_FUNNEL, new Parameter[] { });
    }

    public static void Level15CompleteFunnel()
    {
        LogEvent(Constants.LEVEL_15_COMPLETE_FUNNEL, new Parameter[] { });
    }

    public static void ClickButtonHalloween()
    {
        LogEvent(Constants.CLICK_BUTTON_HALLOWEEN, new Parameter[] { });
    }

    public static void ClaimFirstSkinHalloween()
    {
        LogEvent(Constants.CLAIM_FIRST_SKIN_HALLOWEEN, new Parameter[] { });
    }

    public static void ClickTop100HalloweenButton()
    {
        LogEvent(Constants.CLICK_TOP_100_HALLOWEEN_BUTTON, new Parameter[] { });
    }

    public static void ClaimSkinTop100Halloween()
    {
        LogEvent(Constants.CLAIM_SKIN_TOP_100_HALLOWEEN, new Parameter[] { });
    }

    public static void LogEvent(string name, Parameter[] param)
    {
    }

    public static void LogEvent(string name)
    {
    }

    #region 埋点占位（原 Adjust 事件，SDK 已移除）

    // 原来这里把所有事件打到 Adjust 后台。Adjust 已从工程移除，
    // 方法名与签名原样保留，业务层的调用点一行都不用改，只是不再上报。
    // 以后要接抖音巨量/自家后台，直接把事件名填进这些空方法即可。

    public static void AdjustLogEventPurchaseItem(string token, double revenue, string currency, string transactionId) { }
    public static void AdjustLogEventFirstOpen() { }
    public static void AdjustLogEventPlayLevel1() { }
    public static void AdjustLogEventPlayLevel2() { }
    public static void AdjustLogEventPlayLevel3() { }
    public static void AdjustLogEventPlayLevel4() { }
    public static void AdjustLogEventPlayLevel5() { }
    public static void AdjustLogEventPlayLevel6() { }
    public static void AdjustLogEventPlayLevel7() { }
    public static void AdjustLogEventPlayLevel8() { }
    public static void AdjustLogEventPlayLevel9() { }
    public static void AdjustLogEventPlayLevel10() { }
    public static void AdjustLogEventClaimDailyReward() { }
    public static void AdjustLogEventClaimDailyRewardByAds() { }
    public static void AdjustLogEventClaimX5CoinWinLevel() { }
    public static void AdjustLogEventSkipLoseLevel() { }
    public static void AdjustLogEventClaimGiftProcessWinLevel() { }
    public static void AdjustLogEventShareFb() { }
    public static void AdjustLogEventBuildCastle() { }

    #endregion
}
