using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;
    public GameObject pauseMenuUI;


    // Update is called once per frame
    void Update()
    {
    
   
    }
   public void Pause (InputAction.CallbackContext context)
   {
        if (!context.performed) return;

        if (GameIsPaused)
            ContinueGame();
        else
            PauseGame();
    }

  public void PauseGame()
    {
     pauseMenuUI.SetActive(true);
     Time.timeScale = 0f;
     GameIsPaused = true;
   }
    public void ContinueGame()
    {
     pauseMenuUI.SetActive(false);
     Time.timeScale = 1f;
     GameIsPaused=false;
    
    }

    public void QuitGame()
    { 
        Application.Quit();
        Debug.Log("Quitting");
    }

    public void LoadMenu()

    {
        SceneManager.LoadScene("Menu");

        Debug.Log("Loading Menu!");
    
    }



}

