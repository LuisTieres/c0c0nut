using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI; 

public class Settings : MonoBehaviour
{
    public AudioMixer mainAudioMixer; 
    public Slider volumeSlider;

    private void Start()
    {
    }

    public void ChangeMasterVolume()
    {
        mainAudioMixer.SetFloat("MasterVol", volumeSlider.value);
    }
}
