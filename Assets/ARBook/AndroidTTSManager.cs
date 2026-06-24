using UnityEngine;

public class AndroidTTSManager : MonoBehaviour
{
    AndroidJavaObject tts;
    AndroidJavaObject activity;
    bool isReady;

    [SerializeField] float speechRate = 0.85f;
    [SerializeField] float pitch = 1.05f;

    void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        }

        activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
        {
            tts = new AndroidJavaObject(
                "android.speech.tts.TextToSpeech",
                activity,
                new TTSInitListener(this)
            );
        }));
#endif
    }

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!isReady || tts == null)
        {
            return;
        }

        tts.Call<int>("stop");
        tts.Call<int>("speak", text, 0, null, "ARBook_TTS");
#else
        Debug.Log("[TTS] " + text);
#endif
    }

    public void Stop()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (tts != null)
        {
            tts.Call<int>("stop");
        }
#endif
    }

    void OnDestroy()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (tts != null)
        {
            tts.Call<int>("stop");
            tts.Call("shutdown");
            tts.Dispose();
            tts = null;
        }
#endif
    }

    void OnTTSReady()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaObject locale = new AndroidJavaObject("java.util.Locale", "ko", "KR");

        tts.Call<int>("setLanguage", locale);
        tts.Call<int>("setSpeechRate", speechRate);
        tts.Call<int>("setPitch", pitch);

        locale.Dispose();
#endif
        isReady = true;
    }

    class TTSInitListener : AndroidJavaProxy
    {
        readonly AndroidTTSManager owner;

        public TTSInitListener(AndroidTTSManager owner)
            : base("android.speech.tts.TextToSpeech$OnInitListener")
        {
            this.owner = owner;
        }

        public void onInit(int status)
        {
            if (status == 0)
            {
                owner.OnTTSReady();
            }
        }
    }
}