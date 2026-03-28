using System;
using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] Image brightnessPanel;
    //These are the starting values
    float brightness = 1;
    float music = 0.5f;
    float sfx = 0.5f;
    float masterAudio = 1f;
    Vector2Int resolution;

    public void SetBrightness(float newBrightness)
    {
        brightness = newBrightness;
        brightnessPanel.color = new Color(0,0,0, 1 - brightness);
    }
    public void SetMusic(float newMusic)
    {
        music = newMusic;
    }
    public void SetSFX(float newSFX)
    {
        sfx = newSFX;
    }
    public void SetResolution(Vector2Int newResolution)
    {
        resolution = newResolution;
    }

    public void SetMasterAudio(float newMasterAudio)
    {
        masterAudio = newMasterAudio;
    }

    public float GetBrightness()
    {
        return brightness;
    }
    public float GetMusic()
    {
        return Mathf.Clamp(music * masterAudio, 0, 1);
    }

    public float GetRawMusic()
    {
        return music;
    }

    public float GetSFX()
    { 
        return Mathf.Clamp(sfx * masterAudio, 0, 1);
    }

    public float GetRawSFX()
    {
        return sfx;
    }

    public Vector2Int GetResolution()
    {
        return resolution;
    }

    internal float GetMasterAudio()
    {
        return masterAudio;
    }
}
