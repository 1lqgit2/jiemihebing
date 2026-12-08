using System;
using System.Reflection;
using UnityEngine;

public static class Vibration
{
#if UNITY_ANDROID
    public static AndroidJavaClass unityPlayer;
    public static AndroidJavaObject currentActivity;
    public static AndroidJavaObject vibrator;
    public static AndroidJavaObject context;
    public static AndroidJavaClass vibrationEffect;
#endif
    private static bool initialized = false;

    public static void Init()
    {
        if (initialized) return;
#if UNITY_ANDROID
        if (Application.isMobilePlatform)
        {
            try
            {
                unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                context = currentActivity.Call<AndroidJavaObject>("getApplicationContext");
                if (AndroidVersion >= 26)
                {
                    vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect");
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Vibration] Init failed: " + e.Message);
            }
        }
#endif
        initialized = true;
    }

    static void EnsureInit()
    {
        if (!initialized) Init();
    }

    /// <summary>
    /// 兜底震动：部分 Unity 版本/平台不提供 UnityEngine.Handheld，
    /// 用反射调用，避免编译期 CS0103；运行时找不到类型则静默跳过。
    /// </summary>
    private static MethodInfo _handheldVibrate;
    private static bool _handheldSearched;

    static void FallbackVibrate()
    {
        if (!Application.isMobilePlatform) return;

        if (!_handheldSearched)
        {
            _handheldSearched = true;
            try
            {
                Type t = Type.GetType("UnityEngine.Handheld, UnityEngine.CoreModule");
                if (t == null) t = Type.GetType("UnityEngine.Handheld, UnityEngine");
                if (t != null)
                {
                    _handheldVibrate = t.GetMethod("Vibrate",
                        BindingFlags.Public | BindingFlags.Static, null, Type.EmptyTypes, null);
                }
            }
            catch { }
        }

        try
        {
            if (_handheldVibrate != null) _handheldVibrate.Invoke(null, null);
        }
        catch { }
    }

    ///<summary>
    /// Tiny pop vibration
    ///</summary>
    public static void VibratePop()
    {
        if (!Application.isMobilePlatform) return;
#if UNITY_ANDROID
        Vibrate(50);
#else
        FallbackVibrate();
#endif
    }

    ///<summary>
    /// Small peek vibration
    ///</summary>
    public static void VibratePeek()
    {
        if (!Application.isMobilePlatform) return;
#if UNITY_ANDROID
        Vibrate(100);
#else
        FallbackVibrate();
#endif
    }

    ///<summary>
    /// 3 small vibrations
    ///</summary>
    public static void VibrateNope()
    {
        if (!Application.isMobilePlatform) return;
#if UNITY_ANDROID
        long[] pattern = { 0, 50, 50, 50 };
        Vibrate(pattern, -1);
#else
        FallbackVibrate();
#endif
    }

    ///<summary>
    /// Only on Android
    /// https://developer.android.com/reference/android/os/Vibrator.html#vibrate(long)
    ///</summary>
    public static void Vibrate(long milliseconds)
    {
        if (!Application.isMobilePlatform) return;
#if UNITY_ANDROID
        EnsureInit();
        if (vibrator == null) return;
        try
        {
            if (AndroidVersion >= 26)
            {
                AndroidJavaObject createOneShot = vibrationEffect.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, -1);
                vibrator.Call("vibrate", createOneShot);
            }
            else
            {
                vibrator.Call("vibrate", milliseconds);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Vibration] Vibrate failed: " + e.Message);
        }
#else
        FallbackVibrate();
#endif
    }

    ///<summary>
    /// Only on Android
    /// https://proandroiddev.com/using-vibrate-in-android-b0e3ef5d5e07
    ///</summary>
    public static void Vibrate(long[] pattern, int repeat)
    {
        if (!Application.isMobilePlatform) return;
#if UNITY_ANDROID
        EnsureInit();
        if (vibrator == null) return;
        try
        {
            if (AndroidVersion >= 26)
            {
                AndroidJavaObject createWaveform = vibrationEffect.CallStatic<AndroidJavaObject>("createWaveform", pattern, repeat);
                vibrator.Call("vibrate", createWaveform);
            }
            else
            {
                vibrator.Call("vibrate", pattern, repeat);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Vibration] Vibrate(pattern) failed: " + e.Message);
        }
#else
        FallbackVibrate();
#endif
    }

    ///<summary>
    ///Only on Android
    ///</summary>
    public static void Cancel()
    {
        if (!Application.isMobilePlatform) return;
#if UNITY_ANDROID
        EnsureInit();
        if (vibrator == null) return;
        try
        {
            vibrator.Call("cancel");
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Vibration] Cancel failed: " + e.Message);
        }
#endif
    }

    public static bool HasVibrator()
    {
        if (!Application.isMobilePlatform) return false;
#if UNITY_ANDROID
        EnsureInit();
        if (context == null) return false;
        try
        {
            AndroidJavaClass contextClass = new AndroidJavaClass("android.content.Context");
            string Context_VIBRATOR_SERVICE = contextClass.GetStatic<string>("VIBRATOR_SERVICE");
            AndroidJavaObject systemService = context.Call<AndroidJavaObject>("getSystemService", Context_VIBRATOR_SERVICE);
            return systemService.Call<bool>("hasVibrator");
        }
        catch
        {
            return false;
        }
#elif UNITY_IOS
        return true;
#else
        return false;
#endif
    }

    public static void Vibrate()
    {
        if (!Application.isMobilePlatform) return;
#if UNITY_ANDROID
        Vibrate(50);
#else
        FallbackVibrate();
#endif
    }

    public static int AndroidVersion
    {
        get
        {
            int iVersionNumber = 0;
            if (Application.platform == RuntimePlatform.Android)
            {
                string androidVersion = SystemInfo.operatingSystem;
                int sdkPos = androidVersion.IndexOf("API-");
                if (sdkPos >= 0 && androidVersion.Length >= sdkPos + 6)
                {
                    int.TryParse(androidVersion.Substring(sdkPos + 4, 2), out iVersionNumber);
                }
            }
            return iVersionNumber;
        }
    }
}
