using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;
    
    [SerializeField] private AudioClip musicClip;
    private AudioSource musicSource;
    
    void Start()
    {
        RestoreSavedVolumes();
        
        // Find sources
        musicSource = GetComponent<AudioSource>();
        
        // Start music
        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void RestoreSavedVolumes()
    {
        float overallVolumeDb = ToDecibels(GetOverallVolume());
        float sfxVolumeDb = ToDecibels(GetSfxVolume());
        float voiceVolumeDb = ToDecibels(GetVoiceVolume());
        float  musicVolumeDb = ToDecibels(GetMusicVolume());
        
        _audioMixer.SetFloat("overall_volume", overallVolumeDb); ;
        _audioMixer.SetFloat("sfx_volume", sfxVolumeDb);
        _audioMixer.SetFloat("voice_volume", voiceVolumeDb);
        _audioMixer.SetFloat("music_volume", musicVolumeDb);
    }
    
    public void SetOverallVolume(float newValue)
    {
        _audioMixer.SetFloat("overall_volume", ToDecibels(newValue));
        PlayerPrefs.SetFloat("overall_volume", newValue);
    }

    public void SetSfxVolume(float newValue)
    {
        _audioMixer.SetFloat("sfx_volume", ToDecibels(newValue));
        PlayerPrefs.SetFloat("sfx_volume", newValue);
    }

    public void SetVoiceVolume(float newValue)
    {
        _audioMixer.SetFloat("voice_volume", ToDecibels(newValue));
        PlayerPrefs.SetFloat("voice_volume", newValue);
    }

    public void SetMusicVolume(float newValue)
    {
        _audioMixer.SetFloat("music_volume", ToDecibels(newValue));
        PlayerPrefs.SetFloat("music_volume", newValue);
    }

    public float GetOverallVolume() => PlayerPrefs.GetFloat("overall_volume", 1f);
    public float GetSfxVolume() => PlayerPrefs.GetFloat("sfx_volume", 1f);
    public float GetVoiceVolume() => PlayerPrefs.GetFloat("voice_volume", 1f);
    public float GetMusicVolume() => PlayerPrefs.GetFloat("music_volume", 1f);
    
    static float ToDecibels(float volume01) => Mathf.Log10(Mathf.Max(volume01, 0.0001f)) * 20;
}
