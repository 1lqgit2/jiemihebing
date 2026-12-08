using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LeaderboardNetwork : Popup
{
    [SerializeField] private TextMeshProUGUI text;

    protected override void BeforeShow()
    {
        base.BeforeShow();

        if (Util.NotInternet)
        {
            text.text = "请检查网络连接后重试";
        }
        else
        {
            text.text = "连接中...";
        }
    }
}
