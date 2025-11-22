using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtons : MonoBehaviour
{
    public void StartButton()
    {
        SceneManager.LoadScene("GamePlay");
    }

    public void CreditsButton()
    {
        SceneManager.LoadScene("Credits");
    }

    public void InstructionsButton()
    {
        SceneManager.LoadScene("Instructions");
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}
