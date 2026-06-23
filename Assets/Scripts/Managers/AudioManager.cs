using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance = null;
    public AudioMixer audioMixerMain = null;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            // throw new System.Exception("Já tem outra instancia do " + gameObject.name + ", você está fazendo mal uso do objeto");
        }
        else if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        LoadPlayerPreferences();
    }

    private void LoadPlayerPreferences()
    {
        audioMixerMain.SetFloat(PlayerPreferencesStrings.mainVolume, PlayerPrefs.GetFloat(PlayerPreferencesStrings.mainVolume));
    }

    public static void SetAudioMixerMainVolume(float _volume)
    {
        
    }
}
