using System;
using UnityEngine;

public class RemoteConfigController : Singleton<RemoteConfigController>
{
    [NonSerialized] public int FirstOpenCountLevelWinTurnOnAds = 2;
    [NonSerialized] public int InterstitalTimeLevelCompleted = 30;
    [NonSerialized] public int InterstitalTimeOnLoseCompleted = 30;

    [NonSerialized] public int CountLevelWinShowAds = 2;
    [NonSerialized] public string CurrentVersion = "0";
    [NonSerialized] public string UpdateDescription = "0";
    [NonSerialized] public bool OnlyAdmob = true;
    [NonSerialized] public bool EnableFbLogin = false;
    [NonSerialized] public bool HasIntro = true;
    [NonSerialized] public bool HasCrossAds = false;
    [NonSerialized] public bool IsShowInterLose = false;
    [NonSerialized] public bool isShowBanner = false;
    [NonSerialized] public bool isShowAppOpen = true;

    public bool HasNewUpdate => float.Parse(Application.version) < float.Parse(CurrentVersion);

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
        AdController.Instance.Init();
    }
}
