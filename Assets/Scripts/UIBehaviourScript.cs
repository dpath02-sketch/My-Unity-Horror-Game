using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIBehaviourScript : MonoBehaviour
{
    public Image Exit;
    public TextMeshProUGUI ExitText;
    public Button ExitButton;
    public TextMeshProUGUI roomCounter;
    bool Escaped = false;
    // Start is called before the first frame update
    void Start()
    {
        // Hide menu
        Exit.color = new Color(0, 0, 0, 0);
        ExitText.color = new Color(0, 0, 0, 0);
        ExitButton.interactable = false;
        roomCounter.color = new Color(0, 0, 0, 0);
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
            }
            else
            {
                Exit.color = new Color(0, 0, 0, 0);
                ExitText.color = new Color(0, 0, 0, 0);
                ExitButton.interactable = false;
                roomCounter.color = new Color(0, 0, 0, 0);
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
        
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
}
