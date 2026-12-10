using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UI_Script : MonoBehaviour
{
    //Scripts
    Camera_Script camScript;

    public GameObject PauseMenu;

    //Inputs
    InputAction pauseAction;

    void Start()
    {
        pauseAction = InputSystem.actions.FindAction("Pause");
        camScript = GameObject.FindGameObjectWithTag("Camera Manager").GetComponent<Camera_Script>();
        //camScript = GameObject.FindFirstObjectByType<Camera_Script>();

        PauseMenu.SetActive(false);
    }

    void Update()
    {
        if (pauseAction.IsPressed())
        {
            PauseGame();
        }
    }

    #region Pause Menu
    public void PauseGame()
    {
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void QuitToMain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(0);
    }
    #endregion

    #region Planet 1 Stuff
    
    #endregion

    #region Planet 2 Stuff
    
    #endregion

    #region Planet 3 Stuff

    #endregion
}

