using UnityEngine;
using UnityEngine.UI;
public class SettingModifier : MonoBehaviour
{
    enum SettingType {MasterAudio, Music, SFX, Brightness, Resolution };

    [SerializeField] SettingType type;
    [Tooltip("Be sure to input this in the same order here and in the drop down!")]
    [SerializeField] Vector2Int[] resolutions;
    Selectable elementUI;
    Settings settings;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        settings = FindAnyObjectByType<Settings>();
        elementUI = GetComponent<Selectable>();
        if (settings != null)
            AdjustElementUIValues();
    }

    public void SetNewValue()
    {
        if(settings == null)
        {
            Debug.LogWarning("Note: Settings not found!");
            Debug.Log(elementUI.name);
            return;
        }
        switch(type)
        {
            case SettingType.Brightness:
                Slider slider = (Slider)elementUI;
                Debug.Log("Brightness: " + slider.value);
                settings.SetBrightness(slider.value);
                break;
            case SettingType.MasterAudio:
                slider = (Slider)elementUI;
                Debug.Log("Master: " + slider.value);
                settings.SetMasterAudio(slider.value);
                break;
            case SettingType.Music:
                slider = (Slider)elementUI;
                Debug.Log("Music: " + slider.value);
                settings.SetMusic(slider.value);
                break;
            case SettingType.SFX:
                slider = (Slider)elementUI;
                Debug.Log("SFX: " + slider.value);
                settings.SetSFX(slider.value);
                break;
            case SettingType.Resolution:
                Dropdown dropdown = GetComponent<Dropdown>();
                int value = dropdown.value;
                Debug.Log("Dropdown: " + value);
                if (value >= resolutions.Length || value < 0)
                {
                    Debug.LogError("Resolution will not change, because Value = " + value + " and the length of the array = " + resolutions.Length);
                    return;
                }
                settings.SetResolution(resolutions[value]);
                break;
            default:
                Debug.Log("Unregistered Setting Type! (" + type + ")");
                break;
        }
    }

    public void AdjustElementUIValues()
    {
        if(type == SettingType.Resolution)
        {
            Dropdown dropdown = GetComponent<Dropdown>();
            if (dropdown == null)
                return;
            int resoluteIndex = 0;
            foreach(Vector2Int resolution in resolutions)
            {
                if (resolution == settings.GetResolution())
                    break;
                resoluteIndex++;
            }
            dropdown.value = resoluteIndex;
        }
        else
        {
            Slider slider = (Slider)elementUI;
            switch (type)
            {
                case SettingType.Brightness:
                    slider.value = settings.GetBrightness();
                    break;
                case SettingType.MasterAudio:
                    slider.value = settings.GetMasterAudio();
                    break;
                case SettingType.Music:
                    slider.value = settings.GetRawMusic();
                    break;
                case SettingType.SFX:
                    slider.value = settings.GetRawSFX();
                    break;
                default:
                    Debug.LogWarning("Probably Resolution. Should Not Appear Here! Type: " + type);
                    break;
            }
        }
    }
}
