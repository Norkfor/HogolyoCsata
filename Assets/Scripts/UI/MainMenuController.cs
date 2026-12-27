using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainMenuButtons;
    public GameObject options;

    public Toggle fullscreen;

    public TextMeshProUGUI inputfield;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            options.SetActive(false);
        }

        if(fullscreen.isOn == true)
        {
            inputfield.text = "Fullscreen BE";
        }
        else
        {
            inputfield.text = "Fullscreen KI";
        }

    }

    public void OpenOptions()
    {
        options.SetActive(true);
    }

    public void CloseOptions()
    {
        options.SetActive(false);
    }

    public void ToggleON()
    {
        Screen.fullScreen = fullscreen.isOn;
        Debug.Log("Fullscreen modeban vagyunk");
    }


    public void Game()
    {
        SceneManager.LoadScene("Level1");
    }

    public void Kilepes()
    {
        Application.Quit();
    }

}
