using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private AudioManager _audioManager;
    
    private UIDocument uiDocument;
    private VisualElement root;
    private Slider overallVolumeSlider;
    private Slider sfxVolumeSlider;
    private Slider voiceVolumeSlider;
    private Slider musicVolumeSlider;

    void Awake()
    {
        uiDocument = GetComponent<UIDocument>();

        root = uiDocument.rootVisualElement;
        
        overallVolumeSlider = root.Q<Slider>("overall-volume-slider");
        sfxVolumeSlider = root.Q<Slider>("sfx-volume-slider");
        voiceVolumeSlider = root.Q<Slider>("voice-volume-slider");
        musicVolumeSlider = root.Q<Slider>("music-volume-slider");
        
        overallVolumeSlider.value = _audioManager.GetOverallVolume();
        sfxVolumeSlider.value = _audioManager.GetSfxVolume();
        voiceVolumeSlider.value = _audioManager.GetVoiceVolume();
        musicVolumeSlider.value = _audioManager.GetMusicVolume();
    }

    void OnEnable()
    {
        overallVolumeSlider.RegisterValueChangedCallback(OverallVolumeChanged);
        sfxVolumeSlider.RegisterValueChangedCallback(SfxVolumeChanged);
        voiceVolumeSlider.RegisterValueChangedCallback(VoiceVolumeChanged);
        musicVolumeSlider.RegisterValueChangedCallback(MusicVolumeChanged);
    }
    
    void OnDisable()
    {
        overallVolumeSlider.UnregisterValueChangedCallback(OverallVolumeChanged);
        sfxVolumeSlider.UnregisterValueChangedCallback(SfxVolumeChanged);
        voiceVolumeSlider.UnregisterValueChangedCallback(VoiceVolumeChanged);
        musicVolumeSlider.UnregisterValueChangedCallback(MusicVolumeChanged);
    }

    void OverallVolumeChanged(ChangeEvent<float> evt)
    {
        _audioManager.SetOverallVolume(evt.newValue);
        Debug.Log("Overall volume changed !");
    }
    
    void SfxVolumeChanged(ChangeEvent<float> evt)
    {
        _audioManager.SetSfxVolume(evt.newValue);
        Debug.Log("Sfx volume changed !");
    }
    
    void VoiceVolumeChanged(ChangeEvent<float> evt)
    {
        _audioManager.SetVoiceVolume(evt.newValue);
        Debug.Log("Voice volume changed !");
    }
    
    void MusicVolumeChanged(ChangeEvent<float> evt)
    {
        _audioManager.SetMusicVolume(evt.newValue);
        Debug.Log("Music volume changed !");
    }
}
