using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundController : Singleton<SoundController>
{
    [SerializeField] private AudioSource backgroundAudio;
    [SerializeField] private AudioSource onceAudio;
    private List<AudioClip> audioClips = new List<AudioClip>();

    // 记录已经尝试过 LoadAudioData 的 clip，避免每帧重复触发加载
    private readonly HashSet<AudioClip> loadRequested = new HashSet<AudioClip>();
    // 记录已经告警过的 clip，避免日志刷屏
    private readonly HashSet<AudioClip> warned = new HashSet<AudioClip>();

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
        Init();
    }

    private void Init()
    {
        backgroundAudio.loop = true;

        for (int i = 0; i < Enum.GetNames(typeof(SoundType)).Length; i++)
        {
            SoundData soundData = ResourcesController.Sound.SoundDatas.Find(item => item.SoundType == (SoundType)i);
            audioClips.Add(soundData.Clip);
        }
    }

    /// <summary>
    /// 判断 clip 是否真的可播。
    ///
    /// WebGL（抖音小游戏）里音频是异步解码的：如果 clip 还没加载完就把它交给
    /// 一个 loop = true 的 AudioSource，Unity 每帧都会向 JS 音频层查询 length，
    /// 而 JS 那边 buffer 还是空的，于是抖音 IDE 控制台被
    /// "Trying to get length of sound which is not loaded." 刷满。
    /// 这里先确认 loadState，没加载就主动请求一次并跳过本次播放。
    /// </summary>
    private bool EnsurePlayable(AudioClip clip)
    {
        if (!clip) return false;

        // 注意：clip.length 在未加载时读取同样会触发上面那条日志，必须先判 loadState
        if (clip.loadState == AudioDataLoadState.Loaded)
        {
            if (clip.length > 0f) return true;
            WarnOnce(clip, "时长为 0");
            return false;
        }

        if (clip.loadState == AudioDataLoadState.Unloaded && loadRequested.Add(clip))
        {
            try { clip.LoadAudioData(); }
            catch (Exception e) { Debug.LogWarning($"[Sound] 加载音频失败：{clip.name} {e.Message}"); }
            return false;
        }

        if (clip.loadState == AudioDataLoadState.Failed)
        {
            WarnOnce(clip, "加载失败（抖音小游戏对长音频支持有限，建议换短一点的循环音频）");
        }

        return false;
    }

    private void WarnOnce(AudioClip clip, string reason)
    {
        if (warned.Add(clip))
        {
            Debug.LogWarning($"[Sound] 音频不可用：{clip.name} - {reason}");
        }
    }

    public void PlayOnce(SoundType soundType)
    {
        AudioClip clip = audioClips[(int)soundType];

        if (!Data.SoundState) return;
        if (!EnsurePlayable(clip)) return;

        onceAudio.PlayOneShot(clip);
    }

    public void PlayBackground(SoundType soundType)
    {
        AudioClip clip = audioClips[(int)soundType];

        if (!Data.MusicState) return;

        // 已经在放同一首就不重复设置，避免反复触发加载/查询
        if (backgroundAudio.clip == clip && backgroundAudio.isPlaying) return;

        if (!EnsurePlayable(clip)) return;

        backgroundAudio.clip = clip;
        backgroundAudio.loop = true;
        backgroundAudio.Play();
    }

    public void PauseBackground()
    {
        if (backgroundAudio)
        {
            backgroundAudio.Pause();
        }
    }

    public AudioSource PlayLoop(SoundType soundType)
    {
        AudioClip clip = audioClips[(int)soundType];

        if (!Data.SoundState) return null;
        if (!EnsurePlayable(clip)) return null;

        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.playOnAwake = true;
        audioSource.loop = true;
        audioSource.Play();

        return audioSource;
    }
}
