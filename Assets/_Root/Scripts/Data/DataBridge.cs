using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Purchasing;


public class DataBridge : Singleton<DataBridge>
{
    [SerializeField] private IAPManager iapManager;
    public LevelMap PreviousLevelLoaded;
    public LevelMap NextLevelLoaded;

    private int[] _cacheLevels;

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
        // CheckCacheLevel();
        InitialzieIAP();
    }

    private void InitialzieIAP()
    {
        if (!iapManager.IsInitialize)
        {
            iapManager.Initialized(new[]
            {
                    new IAPData(Constants.IAP_PACK1, ProductType.Consumable.ToString()), new IAPData(Constants.IAP_PACK2, ProductType.Consumable.ToString()),
                    new IAPData(Constants.IAP_PACK3, ProductType.Consumable.ToString()), new IAPData(Constants.IAP_REMOVE_ADS, ProductType.NonConsumable.ToString()),
                    new IAPData(Constants.IAP_UNLOCK_HERO, ProductType.NonConsumable.ToString()), new IAPData(Constants.IAP_VIP, ProductType.NonConsumable.ToString()),
            });
        }

    }

    public void CheckCacheLevel()
    {
        bool flagOutLevel = false;
        if (Data.CurrentLevel > ResourcesController.Config.MaxLevelCanReach)
        {
            _cacheLevels = new int[ResourcesController.Config.MaxLevelWithOutTutorial];

            for (int i = 0; i < ResourcesController.Config.MaxLevelWithOutTutorial; i++)
            {
                _cacheLevels[i] = Data.GetCacheLevelIndex(i);
                if (_cacheLevels[i] >= ResourcesController.Config.MaxLevelCanReach) flagOutLevel = true;
            }

            if (flagOutLevel) MakeCacheLevel();
        }
    }

    public void MakeCacheLevel()
    {
        var tempList = new List<int>();
        for (int i = 0; i < ResourcesController.Config.MaxLevelCanReach; i++)
        {
            if (ResourcesController.Config.LevelSkips.Contains(i)) continue;
            tempList.Add(i);
        }

        tempList.Shuffle();

        _cacheLevels = new int[ResourcesController.Config.MaxLevelWithOutTutorial];

        for (int i = 0; i < tempList.Count; i++)
        {
            Data.SetCacheLevelIndex(i, tempList[i]);
            _cacheLevels[i] = tempList[i];
        }
    }

    public async Task<(GameObject, int, int)> GetLevel(int levelIndex)
    {
        // if (levelIndex > ResourcesController.Config.MaxLevelCanReach - 1)
        // {
        //     var temp = (levelIndex - ResourcesController.Config.MaxLevelCanReach) % (ResourcesController.Config.MaxLevelWithOutTutorial);
        //     if (Data.CountPlayLevel >= ResourcesController.Config.MaxLevelWithOutTutorial)
        //     {
        //         MakeCacheLevel();
        //         Data.CountPlayLevel = 0;
        //     }
        //     else
        //     {
        //         if (_cacheLevels == null || _cacheLevels.Length == 0 || _cacheLevels.Count(_ => _ == 0) > 0 || _cacheLevels.Length <= temp || _cacheLevels[temp] == 0)
        //         {
        //             MakeCacheLevel();
        //         }
        //         else
        //         {
        //             if (_cacheLevels != null && _cacheLevels.Length > 0)
        //             {
        //                 var flagLevel = false;
        //                 for (int i = 0; i < _cacheLevels.Length; i++)
        //                 {
        //                     if (_cacheLevels[i] >= ResourcesController.Config.MaxLevelCanReach)
        //                     {
        //                         flagLevel = true;
        //                         break;
        //                     }
        //                 }

        //                 if (flagLevel)
        //                 {
        //                     MakeCacheLevel();
        //                 }
        //             }
        //         }
        //     }

        //     var obj = await Addressables.LoadAssetAsync<GameObject>(string.Format(Constants.LEVEL_FORMAT, _cacheLevels[temp] + 1)).Task;
        //     return (obj, _cacheLevels[temp], levelIndex);
        // }
        if (levelIndex > ResourcesController.Config.MaxLevelCanReach - 1)
        {
            // 包内只保留前 MaxLevelCanReach 关，超出后在这些关卡里循环
            levelIndex = Random.Range(0, ResourcesController.Config.MaxLevelCanReach);
        }

        // 关卡改为 Resources 加载。
        // 抖音 WebGL 方案下，StreamingAssets 不是一个可直读的目录：Application.streamingAssetsPath
        // 返回的是网址，TTSDK 没拿到可用前缀时会填占位域名 https://dummy.dummy.dummy，
        // 于是 Addressables 读 settings.json 一定失败（RuntimeData is null），关卡全丢。
        // 关卡 prefab 现放在 Assets/_Root/Resources/Levels/ 下，随首包下发，不需要任何网络请求。
        await Task.Yield();

        string levelPath = string.Format(Constants.LEVEL_RESOURCES_FORMAT, levelIndex + 1);
        GameObject levelObject = Resources.Load<GameObject>(levelPath);
        if (levelObject == null)
        {
            Debug.LogError("[Level] Resources 里找不到关卡 " + levelPath +
                           "，请确认 Assets/_Root/Resources/Levels/" + levelPath + ".prefab 存在");
        }

        return (levelObject, levelIndex, levelIndex);
    }
}