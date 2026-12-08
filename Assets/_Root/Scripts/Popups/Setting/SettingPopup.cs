using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using I2.Loc;

public class SettingPopup : Popup
{
    [SerializeField] private GameObject purchaseButton;
    [SerializeField] private TextMeshProUGUI versionText;
    [SerializeField] private GameObject updateButton;
    [SerializeField] private GameObject block;

    private void Awake() { purchaseButton.SetActive(false); }

    protected override void BeforeShow()
    {
        base.BeforeShow();

        //versionText.text = $"Version {Application.version}";
        versionText.GetComponent<LocalizationParamsManager>().SetParameterValue("VALUE", Application.version.ToString(), true);
#if UNITY_IOS
        purchaseButton.SetActive(true);
#endif
        updateButton.SetActive(RemoteConfigController.Instance.HasNewUpdate);
    }

    public void OnClickUpdateButton()
    {
#if UNITY_ANDROID
        Application.OpenURL("market://details?id=com.gamee.herotowerwar");
#else
        Application.OpenURL("itms-apps://itunes.apple.com/app/id1570840391");
#endif
    }

    public void OnClickRateUs() { RatingController.Instance.LinkToStore(); }

    // 原来的「选择语言」入口已移除：游戏只保留简体中文，
    // I2Languages 表里四列语言数据全部是简体中文，切了也一样。

    #region connect

    // 原来的「备份 / 恢复存档」走的是 PlayFab 云存档 + Facebook 登录，
    // 两个 SDK 都已从工程移除，这里保留按钮方法但只弹提示，
    // 避免设置页有按钮点了完全没反应。

    private void ShowUnavailable()
    {
        PopupController.Instance.Show<NotificationPopup>("存档备份/恢复暂未开放");
    }

    private void SetActiveBlock(bool state)
    {
        if (block != null)
        {
            block.SetActive(state);
        }
    }

    public void OnButtonRestoreDataPressed()
    {
        ShowUnavailable();
    }

    public void OnButtonBackupPressed()
    {
        ShowUnavailable();
    }

    #endregion
}
