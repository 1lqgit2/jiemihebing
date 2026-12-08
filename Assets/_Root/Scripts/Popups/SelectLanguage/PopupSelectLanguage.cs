using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 语言选择弹窗。
///
/// 游戏现在只做简体中文：I2Languages 表里四列语言数据全部填的是简体中文，
/// 不管选哪个语言显示的都是中文，切换本身已经没有意义，所以切换逻辑已删除。
///
/// 弹窗预制体仍保留在 PopupController 的数组里（直接删预制体会让数组出现空引用，
/// 导致 Initialize 时 Instantiate(null) 报错），但设置页的入口按钮已经隐藏，
/// 正常流程下不会再打开。万一被打开，这里只留一个关闭按钮。
/// </summary>
public class PopupSelectLanguage : Popup
{
    [SerializeField] private Button btnOk;

    private void Start()
    {
        if (btnOk == null)
        {
            return;
        }

        btnOk.onClick.RemoveListener(OnClickClose);
        btnOk.onClick.AddListener(OnClickClose);
    }

    private void OnClickClose()
    {
        Close();
    }
}
