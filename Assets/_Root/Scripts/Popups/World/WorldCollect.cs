using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WorldCollect : MonoBehaviour
{
    [SerializeField] private GameObject visitButton;
    [SerializeField] private GameObject lockButton;
    [SerializeField] private TextMeshProUGUI level;
    [SerializeField] private Image background;
    [SerializeField] private GameObject noti;

    private WorldResources worldResources;
    private WorldCollectPopup worldCollectPopup;

    public void Init(WorldResources worldResources, WorldCollectPopup worldCollectPopup)
    {
        this.worldResources = worldResources;
        this.worldCollectPopup = worldCollectPopup;
    }

    public void Reset()
    {
        HideAll();
        background.sprite = worldResources.background;
        if (Data.CurrentLevel >= worldResources.LevelUnlock)
        {
            visitButton.SetActive(true);
            noti.SetActive(ResourcesController.Universe.IsNoti(worldResources));
        }
        else
        {
            lockButton.SetActive(true);
            // 原来是硬编码 "Level xxx"，走本地化后中文环境显示“等级 xxx”
            level.text = I2.Loc.LocalizationManager.GetTranslation("txtLevel") + " " + worldResources.LevelUnlock;
        }
    }

    private void HideAll()
    {
        visitButton.SetActive(false);
        lockButton.SetActive(false);
    }

    public void OnClickVisitButton()
    {
        Data.WorldCurrent = worldResources.WorldType;
        worldCollectPopup.Close();
        EventController.CastleReseted();
    }
}
