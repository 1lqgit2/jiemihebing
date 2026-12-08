using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[DefaultExecutionOrder(-10000)]
public class ResourcesController : Singleton<ResourcesController>
{
    [SerializeField] private SkinResources heroResources;
    [SerializeField] private SkinResources princessResources;
    [SerializeField] private SoundResources soundResources;
    [SerializeField] private UniverseResources universeResources;
    [SerializeField] private DailyRewardResources dailyRewardResources;
    [SerializeField] private QuestResources questResources;
    [SerializeField] private ConfigResources config;
    [SerializeField] private AchievementResources achievement;
    [SerializeField] private DailyQuestResources dailyQuest;
    [SerializeField] private LibraryResources library;
    [SerializeField] private CountryResources country;
    [SerializeField] private DailyRewardEventResources dailyRewardEventResources;

    // 静态资源改成「按需自取」：既能用场景实例上的赋值，也能应对
    // 直接从 HomeScene / GameScene 开始 Play（这两个场景里没有 ResourcesController 实例）的情况。
    static SkinResources hero;
    static SkinResources princess;
    static SoundResources sound;
    static UniverseResources universe;
    static DailyRewardResources dailyReward;
    static QuestResources quest;
    static ConfigResources configData;
    static AchievementResources achievementData;
    static DailyQuestResources dailyQuestData;
    static LibraryResources libraryData;
    static CountryResources countryData;
    static DailyRewardEventResources dailyEventReward;

    public static SkinResources Hero { get { EnsureStatic(); return hero; } }
    public static SkinResources Princess { get { EnsureStatic(); return princess; } }
    public static SoundResources Sound { get { EnsureStatic(); return sound; } }
    public static UniverseResources Universe { get { EnsureStatic(); return universe; } }
    public static DailyRewardResources DailyReward { get { EnsureStatic(); return dailyReward; } }
    public static QuestResources Quest { get { EnsureStatic(); return quest; } }
    public static ConfigResources Config { get { EnsureStatic(); return configData; } }
    public static AchievementResources Achievement { get { EnsureStatic(); return achievementData; } }
    public static DailyQuestResources DailyQuest { get { EnsureStatic(); return dailyQuestData; } }
    public static LibraryResources Library { get { EnsureStatic(); return libraryData; } }
    public static CountryResources Country { get { EnsureStatic(); return countryData; } }
    public static DailyRewardEventResources DailyEventReward { get { EnsureStatic(); return dailyEventReward; } }

    public static List<SkinData> SkinRescuePartys = new List<SkinData>();
    public static List<SkinData> SkinsTG = new List<SkinData>();

    static bool staticsLoaded;
    static bool listsBuilt;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);

        Init();

        if (Data.DateTimeStart == "")
        {
            Data.DateTimeStart = DateTime.Now.ToString();
        }

        if (Data.DateTimeStartRescueParty == "")
        {
            Data.DateTimeStartRescueParty = DateTime.Now.ToString();
        }

        BuildStaticLists();
    }

    private void Start()
    {
        ResetStatic();
    }

    private void Init()
    {
        staticsLoaded = true;

        hero = Pick(heroResources, hero, "HeroResources");
        princess = Pick(princessResources, princess, "PrincessResources");
        sound = Pick(soundResources, sound, "SoundResources");
        universe = Pick(universeResources, universe, "UniverseResources");
        dailyReward = Pick(dailyRewardResources, dailyReward, "DailyRewardResources");
        quest = Pick(questResources, quest, "QuestResources");
        configData = Pick(config, configData, "ConfigResources");
        achievementData = Pick(achievement, achievementData, "AchievementResources");
        dailyQuestData = Pick(dailyQuest, dailyQuestData, "DailyQuestResources");
        libraryData = Pick(library, libraryData, "LibraryResources");
        countryData = Pick(country, countryData, "CountryResources");
        dailyEventReward = Pick(dailyRewardEventResources, dailyEventReward, "DailyRewardEventResources");
    }

    private static T Pick<T>(T fromScene, T cached, string resourceName) where T : ScriptableObject
    {
        if (fromScene != null) return fromScene;
        if (cached != null) return cached;
        var loaded = Resources.Load<T>(resourceName);
        if (loaded == null)
        {
            Debug.LogError("[ResourcesController] 没找到 Resources/" + resourceName + ".asset");
        }
        return loaded;
    }

    // 场景里没有 ResourcesController 实例时（例如直接从 HomeScene 开始 Play），
    // 第一次访问静态资源就从 Resources 目录自己加载一份。
    private static void EnsureStatic()
    {
        if (staticsLoaded) return;
        staticsLoaded = true;

        // 已经被场景实例的 Awake 赋过值，不用重复加载
        if (hero != null && configData != null) return;

        var inst = Instance;
        if (inst != null)
        {
            inst.Init();
        }
        else
        {
            Debug.LogWarning("[ResourcesController] 当前场景没有 ResourcesController 实例，已直接从 Resources 加载资源。");
            hero = LoadResource<SkinResources>("HeroResources", hero);
            princess = LoadResource<SkinResources>("PrincessResources", princess);
            sound = LoadResource<SoundResources>("SoundResources", sound);
            universe = LoadResource<UniverseResources>("UniverseResources", universe);
            dailyReward = LoadResource<DailyRewardResources>("DailyRewardResources", dailyReward);
            quest = LoadResource<QuestResources>("QuestResources", quest);
            configData = LoadResource<ConfigResources>("ConfigResources", configData);
            achievementData = LoadResource<AchievementResources>("AchievementResources", achievementData);
            dailyQuestData = LoadResource<DailyQuestResources>("DailyQuestResources", dailyQuestData);
            libraryData = LoadResource<LibraryResources>("LibraryResources", libraryData);
            countryData = LoadResource<CountryResources>("CountryResources", countryData);
            dailyEventReward = LoadResource<DailyRewardEventResources>("DailyRewardEventResources", dailyEventReward);
        }

        ResetStatic();
        BuildStaticLists();
    }

    private static T LoadResource<T>(string resourceName, T cached) where T : ScriptableObject
    {
        if (cached != null) return cached;
        var loaded = Resources.Load<T>(resourceName);
        if (loaded == null)
        {
            Debug.LogError("[ResourcesController] 没找到 Resources/" + resourceName + ".asset");
        }
        return loaded;
    }

    private static void ResetStatic()
    {
        if (hero != null) hero.Reset();
        if (princess != null) princess.Reset();
        if (dailyQuestData != null) dailyQuestData.Reset();
        if (libraryData != null) libraryData.Reset();
        if (achievementData != null) achievementData.Reset();
    }

    private static void BuildStaticLists()
    {
        if (listsBuilt) return;
        listsBuilt = true;

        GetSkinRescueParty();
        GetSkinsTG();
    }

    public static void GetSkinRescueParty()
    {
        if (Princess == null || Hero == null) return;

        SkinRescuePartys.Clear();
        AddSkin(SkinRescuePartys, Princess.SkinDatas, RescuePartyType.Princess);
        AddSkin(SkinRescuePartys, Hero.SkinDatas, RescuePartyType.Hero);
        AddSkin(SkinRescuePartys, Hero.SkinDatas, RescuePartyType.Hero2);
        AddSkin(SkinRescuePartys, Princess.SkinDatas, RescuePartyType.Top100);
    }

    public static void GetSkinsTG()
    {
        if (Princess == null || Hero == null) return;

        SkinsTG.Clear();
        var a = Hero.SkinDatas.FindAll(data => data != null && data.TGType == TGType.Hero);
        if (a != null) SkinsTG.AddRange(a);
        var top = Princess.SkinDatas.Find(data => data != null && data.TGType == TGType.Top100);
        if (top != null) SkinsTG.Add(top);
    }

    private static void AddSkin(List<SkinData> list, List<SkinData> source, RescuePartyType type)
    {
        if (source == null) return;
        var data = source.Find(d => d != null && d.RescuePartyType == type);
        if (data != null) list.Add(data);
    }

    public static void ReceiveSkinRescueParty(Action action)
    {
        if (Data.TimeToRescueParty.TotalMilliseconds <= 0)
        {
            SkinData data = SkinRescuePartys.Find(data => data != null && data.RescuePartyType == RescuePartyType.Top100);
            if (data != null && !data.IsUnlocked)
            {
                LeaderboardRescuePartyController.Instance.IsTop100(() =>
                {
                    action?.Invoke();
                });
            }
        }
    }

    public static int TotalSkinUnlocked()
    {
        if (Hero == null || Princess == null) return 0;
        return Hero.TotalSkinUnlocked() + Princess.TotalSkinUnlocked();
    }
}
