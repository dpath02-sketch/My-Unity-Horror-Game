using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;

public class UIBehaviourScript : MonoBehaviour, IConfigs
{
    public Image Exit;
    public TextMeshProUGUI ExitText;
    public Button ExitButton;
    public TextMeshProUGUI roomCounter;
    public TextMeshProUGUI fPSCounter;
    bool Escaped = false;
    private List<float> deltas = new List<float>();
    private List<float> times = new List<float>();
    private bool showFPS = true;
    // Start is called before the first frame update
    void Start()
    {
        // Hide menu
        Exit.color = new Color(0, 0, 0, 0);
        ExitText.color = new Color(0, 0, 0, 0);
        ExitButton.interactable = false;
        roomCounter.color = new Color(0, 0, 0, 0);
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (UnityEngine.Input.GetKeyDown("escape"))
        {
            if (Escaped)
            {
                Escaped = false;
            }
            else
            {
                Escaped = true;
            }
            if (Escaped)
            {
                Exit.color = new Color(0.9F, 0.9F, 0.675F, 1);
                ExitText.color = new Color(0.9F, 0.9F, 0.675F, 1);
                ExitButton.interactable = true;
                roomCounter.color = new Color(0.9F, 0.9F, 0.675F, 1);
                Cursor.lockState = CursorLockMode.None;
                Time.timeScale = 0;
            }
            else
            {
                Exit.color = new Color(0, 0, 0, 0);
                ExitText.color = new Color(0, 0, 0, 0);
                ExitButton.interactable = false;
                roomCounter.color = new Color(0, 0, 0, 0);
                Cursor.lockState = CursorLockMode.Locked;
                Time.timeScale = 1;
            }
        }
        fPSCounter.text = "FPS: " + FPSCalculator().ToString();
    }

    private int FPSCalculator()
    {
        deltas.Add(Time.unscaledDeltaTime);
        times.Add(Time.unscaledTime);
        for (int i = 0; i < deltas.Count; i += 1)
        {
            if (times[i] < Time.unscaledTime - 1)
            {
                deltas.RemoveAt(i);
                times.RemoveAt(i);
                i -= 1; // Cause the next one will still be at the same index
            }
        }
        return Mathf.CeilToInt(1 / deltas.Average());
    }
    public void Quit()
    {
        ConfigManager.instance.SaveConfigs();
        SceneManager.LoadScene("MainMenu");
    }

    public void SetRoom(int value)
    {
        roomCounter.text = (value - 3).ToString();
    }

    public void LoadConfigs(Configs configs)
    {
        this.showFPS = configs.showFPS;
        if (showFPS)
        {
            fPSCounter.color = new Color(0.9F, 0.9F, 0.675F, 1);
        }
        else
        {
            fPSCounter.color = new Color(0, 0, 0, 0);
        }
    }

    public void SaveConfigs(ref Configs configs)
    {
        configs.showFPS = this.showFPS;
    }
}
