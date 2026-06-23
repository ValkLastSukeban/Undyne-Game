using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    [SerializeField] private Slider mainVolumeSlider = null;

    private void Start()
    {
        LoadPlayerPreferencesData();
    }

    private void LoadPlayerPreferencesData()
    {
        AudioManager.Instance.audioMixerMain.GetFloat(PlayerPreferencesStrings.mainVolume, out float _mainVolume);
        mainVolumeSlider.value = _mainVolume;
    }

    public void SetMasterVolume(float _mainVolume)
    {
        AudioManager.Instance.audioMixerMain.SetFloat(PlayerPreferencesStrings.mainVolume, _mainVolume);
    }

    public void OnSaveClick()
    {
        AudioManager.Instance.audioMixerMain.GetFloat(PlayerPreferencesStrings.mainVolume, out float _mainVolume);
        PlayerPrefs.SetFloat(PlayerPreferencesStrings.mainVolume, _mainVolume);
        PlayerPrefs.Save();
    }

    public void OnCancelClick()
    {
        LoadPlayerPreferencesData();
    }
}
