using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundsVolumeChanger : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup _audioMixerGroup;
    [SerializeField] private String _parameterName;

    public void SetVolume(float volume)
    {
        _audioMixerGroup.audioMixer.SetFloat(_parameterName, Mathf.Log10(volume) * 20);

        if (volume == 0)
        {
            _audioMixerGroup.audioMixer.SetFloat(_parameterName, -80f);
        }
    }
}
