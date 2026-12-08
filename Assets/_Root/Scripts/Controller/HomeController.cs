using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using System;
using UnityEngine.Purchasing;

public class HomeController : Singleton<HomeController>
{
    [SerializeField] private GameObject rescuePartyButton;
    [SerializeField] private GameObject fbLoginButton;
    [SerializeField] private GameObject removeAdsButton;
    [SerializeField] private Image overlay;
    [SerializeField] private CanvasScaler canvasScaler;
    [SerializeField] private GameObject backgroundHalloween;
    [SerializeField] private GameObject debugButton;
    public GameObject BackgroundTG;

    public void OnClickDebugButton()
    {
        PopupController.Instance.Show<DebugPopup>(null, ShowAction.DoNothing);
    }

    protected override void Awake()
    {
        base.Awake();

        CheckButton();

        if (overlay != null)
        {
            overlay.DOFade(1, 0);
        }
    }

    public void OnPurchaseSuccessRemoveAds()
    {
        // Data.IsRemovedAds = true;
        // CheckButton();
        //
        // AnalyticController.AdjustLogEventPurchaseItem("o6ssbb", 2.99f, "USD", product.transactionID);
        IAPManager.Instance.PurchaseProduct(Constants.IAP_REMOVE_ADS);
    }

    public void CheckButton()
    {
        // Facebook 登录按钮：FB SDK 已移除，抖音环境也不需要，直接隐藏
        if (fbLoginButton != null)
        {
            fbLoginButton.SetActive(false);
        }

        // 「去广告」付费按钮：抖音小游戏没有这条内购链路，按需求去掉入口
        if (removeAdsButton != null)
        {
            removeAdsButton.SetActive(false);
        }

        if (rescuePartyButton != null)
        {
            rescuePartyButton.SetActive(Data.TimeToRescueParty.TotalMilliseconds > 0);
        }

        if (debugButton != null)
        {
            var config = ResourcesController.Config;
            debugButton.SetActive(config != null && config.EnableTest);
        }
    }

    private void Start()
    {
        if (canvasScaler != null && Camera.main != null)
        {
            canvasScaler.matchWidthOrHeight = Camera.main.aspect > .7f ? 1 : 0;
        }

        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlayBackground(SoundType.BackgroundHome);
        }

        FadeOutOverlay();
        CheckNewUpdatePopup();
        CheckAchievementDailyQuest();
        CheckRescueParty();
        CheckTG();
        checkAllEvent();

        if (AdController.Instance != null)
        {
            AdController.Instance.Request();
            AdController.Instance.HideBanner();
        }
    }

    private void CheckAchievementDailyQuest()
    {
        // NotificationController.Instance.CheckDailyQuestRepeat();
        // NotificationController.Instance.CheckDailyRewardRepeat();

        var achievement = ResourcesController.Achievement;
        var dailyQuest = ResourcesController.DailyQuest;
        if (achievement == null || dailyQuest == null) return;

        achievement.IncreaseByType(AchievementType.PlayToLevel);

        achievement.CheckCompleteCastle();
        dailyQuest.CheckCompleteCastle();
    }

    private void CheckTG()
    {
        if (BackgroundTG != null)
        {
            BackgroundTG.SetActive(TGDatas.IsInTG);
        }
    }

    private void CheckRescueParty()
    {
        if (backgroundHalloween != null)
        {
            backgroundHalloween.SetActive(Data.TimeToRescueParty.TotalMilliseconds > 0);
        }

        ResourcesController.ReceiveSkinRescueParty(() =>
        {
            PopupController.Instance.Show<RescuePartyReceiveSkinPopup>();
        });
    }

    public void TapToStart()
    {
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlayOnce(SoundType.ButtonStart);
        }

        if (overlay == null)
        {
            SceneManager.LoadSceneAsync(Constants.GAME_SCENE);
            return;
        }

        overlay.gameObject.SetActive(true);
        FadeInOverlay(() =>
        {
            SceneManager.LoadSceneAsync(Constants.GAME_SCENE);
        });
    }

    private void FadeInOverlay(Action action = null)
    {
        if (overlay == null)
        {
            action?.Invoke();
            return;
        }

        overlay.gameObject.SetActive(true);
        overlay.DOFade(1, .3f).OnComplete(() =>
        {
            action?.Invoke();
        });
    }

    private void FadeOutOverlay()
    {
        if (overlay == null) return;

        overlay.DOFade(0, .3f).OnComplete(() =>
        {
            overlay.gameObject.SetActive(false);
        });
    }

    public void OnClickDailyButton()
    {
        AnalyticController.ClickDailyReward();
        PopupController.Instance.Show<DailyRewardPopup>();

    }

    public void OnClickCastleButton()
    {
        PopupController.Instance.Show<WorldPopup>();
    }

    public void OnClickSkinButton()
    {
        PopupController.Instance.Show<SkinPopup>();
    }

    public void OnClickAchievementButton()
    {
        PopupController.Instance.Show<AchievementPopup>();
    }

    public void OnClickSettingButton()
    {
        PopupController.Instance.Show<SettingPopup>();
    }

    public void OnClickFacebookButton()
    {
        PopupController.Instance.Show<FacebookPopup>();
    }

    public void OnClickDailyQuestButton()
    {
        PopupController.Instance.Show<DailyQuestPopup>();
    }

    public void OnClickAchievementDailyQuestButton()
    {
        PopupController.Instance.Show<AchievementDailyQuestPopup>();
    }

    public void OnClickLibraryButton()
    {
        PopupController.Instance.Show<LibraryPopup>();
    }

    public void OnClickLeaderboardButton()
    {
        AnalyticController.ClickRankButton();
        LeaderboardController.Instance.Show();
    }

    public void OnClickLeaderboardRescuePartyButton()
    {
        LeaderboardRescuePartyController.Instance.Show();
    }

    public void OnClickRescuePartyButton()
    {
        Data.FirstOpenRescuePartyInHome = false;
        PopupController.Instance.Show<RescuePartyPopup>();
    }

    public void CheckNewUpdatePopup()
    {
        if (RemoteConfigController.Instance == null) return;

        if (RemoteConfigController.Instance.HasNewUpdate && !Data.DontShowUpdateAgain)
        {
            DOTween.Sequence().AppendInterval(.5f).AppendCallback(() =>
            {
                PopupController.Instance.Show<NewUpdatePopup>();
            });
        }
    }

    public void OnClickHalloweenButton()
    {
        AnalyticController.ClickButtonHalloween();
        PopupController.Instance.Show<CoomingSoonPopup>();
    }

    public void OnClickDailyEvent()
    {
        PopupController.Instance.Show<DailyRewardPopupEvent>();

    }
    private void checkAllEvent()
    {
        // var haveTime = Util.GetStateItemDaily(Data.DailyRewardEventCurrent, Data.DailyRewardEventCurrent);
        var eventResources = ResourcesController.DailyEventReward;
        if (eventResources == null || eventResources.EventCollectRewards == null) return;

        var data = eventResources.EventCollectRewards;
        for (int i = 0; i < data.Count; i++)
        {
            var itemData = data[i];
            checkHaveItem(itemData);
        }
    }
    private void checkHaveItem(ItemConfigCollectEvent item)
    {
        for (int i = 0; i < TGDatas.ClaimedItems.Length; i++)
        {
            var id = TGDatas.ClaimedItems[i];
            if (item.Id == id)
            {
                if (!item.isSkinPrincess)
                {
                    var dataSkin = ResourcesController.Hero.SkinDatas[item.SkinId];
                    if (!dataSkin.IsUnlocked)
                        dataSkin.IsUnlocked = true;
                }
                else
                {
                    var dataSkin = ResourcesController.Princess.SkinDatas[item.SkinId];
                    if (!dataSkin.IsUnlocked)
                        dataSkin.IsUnlocked = true;
                }


            }
        }
    }
}