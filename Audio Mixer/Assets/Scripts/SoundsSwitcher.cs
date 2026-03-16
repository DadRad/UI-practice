using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;

public class SoundsSwitcher : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup _audioMixerGroup;

    private bool _isSoundsEnabled = true;
    private string _masterVolume = "Master";

    public void SwitchSoundsState()
    {
        if (_isSoundsEnabled)
        {
            _audioMixerGroup.audioMixer.SetFloat(_masterVolume, -80f);
            _isSoundsEnabled = false;
        }
        else
        {
            _audioMixerGroup.audioMixer.SetFloat(_masterVolume, 0f);
            _isSoundsEnabled = true;
        }
    }
}
