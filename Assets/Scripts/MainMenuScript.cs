using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour, IConfigs
{
    public string StartScene = "SampleScene";
    public Slider sensitivitySlider;
    public TextMeshProUGUI sensitivityText;
    public Slider fovSlider;
    public TextMeshProUGUI fovText;
    public Toggle sprintToggle;
    public Slider volumeSlider;
    public TextMeshProUGUI volumeText;
    public Slider musicSlider;
    public TextMeshProUGUI musicText;
    public Toggle showFPS;
    public Toggle deaf;
    public List<Image> settingsImages;
    public List<TextMeshProUGUI> settingsTexts;
    public List<Slider> settingsSliders;
    public List<Toggle> settingsToggles;
    private bool showSettings = true;
    // Start is called before the first frame update
    void Start()
    {
        ShowSettinngs();
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NewGame()
    {
        // Wipe data, save configs
        SaveManager.instance.NewSave();
        SaveManager.instance.SaveSave();
        ConfigManager.instance.SaveConfigs();
        SceneManager.LoadScene("SampleScene");
    }

    public void LoadGame()
    {
        // Save configs, data should be saved and loaded by other scene. no point loading now.
        ConfigManager.instance.SaveConfigs(); //TODO ebidance 4 fweeza
        SceneManager.LoadScene("SampleScene");
    }

    public void ShowSettinngs()
    {
        if (showSettings)
        {
            showSettings = false;
        }
        else
        {
            showSettings = true;
        }
        if (showSettings)
        {
            // List o. images. includes slider components
            foreach (Image image in settingsImages)
            {
                image.color = new Color(0.9F, 0.9F, 0.675F, 1);
            }
            // List of texts (menu could have more than 1)
            foreach (TextMeshProUGUI text in settingsTexts)
            {
                text.color = new Color(0.9F, 0.9F, 0.675F, 1);
            }
            // Slider visuals are covered by the images list. just dissable interactions
            foreach (Slider slider in settingsSliders)
            {
                slider.interactable = true;
            }
            foreach (Toggle toggle in settingsToggles)
            {
                toggle.interactable = true;
            }
        }
        else
        {
             foreach (Image image in settingsImages)
            {
                image.color = new Color(0, 0, 0, 0);
            }
            foreach (TextMeshProUGUI text in settingsTexts)
            {
                text.color = new Color(0, 0, 0, 0);
            }
            foreach (Slider slider in settingsSliders)
            {
                slider.interactable = false;
            }
            foreach (Toggle toggle in settingsToggles)
            {
                toggle.interactable = false;
            }
        }
    }

    public void QuitGame()
    {
        ConfigManager.instance.SaveConfigs();
        Application.Quit();
    }

    public void SensitivityUpdate()
    {
        sensitivityText.text = (sensitivitySlider.value / 10).ToString("0.0") + " degrees/pixel";
    }

    public void FovUpdate()
    {
        fovText.text = fovSlider.value.ToString() + " degrees";
    }

    public void VolumeUpdate()
    {
        volumeText.text = volumeSlider.value.ToString() + "%";
    }

    public void MusicUpdate()
    {
        musicText.text = musicSlider.value.ToString() + "%";
    }

    // Gotta get em configs
    public void LoadConfigs(Configs configs)
    {
        sensitivitySlider.value = configs.turnRateConfig;
        SensitivityUpdate();
        fovSlider.value = configs.fovConfig;
        FovUpdate();
        sprintToggle.isOn = configs.sprintToggle;
        volumeSlider.value = configs.volume;
        VolumeUpdate();
        musicSlider.value = configs.volumeMusic;
        MusicUpdate();
        showFPS.isOn = configs.showFPS;
        deaf.isOn = configs.deaf;
    }

    public void SaveConfigs(ref Configs configs)
    {
        configs.turnRateConfig = sensitivitySlider.value;
        configs.fovConfig = fovSlider.value;
        configs.sprintToggle = sprintToggle.isOn;
        configs.volume = volumeSlider.value;
        configs.volumeMusic = musicSlider.value;
        configs.showFPS = showFPS.isOn;
        configs.deaf = deaf.isOn;
    }
}
