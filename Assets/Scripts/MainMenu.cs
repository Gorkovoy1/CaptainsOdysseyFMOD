using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    private void Start()
    {
        MusicManagerFMOD.instance.PlayMenuMusic();
    }

    public void PlayGame()
    { 
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

    }

    public void QuitGame()
    {
        Debug.Log("Quit button pressed");

        Application.Quit();
    }

}
