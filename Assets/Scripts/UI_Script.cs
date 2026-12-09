using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class UI_Script : MonoBehaviour
{
    public GameObject PauseMenu;
    public Camera_Script camScript;

    InputAction pauseAction;

    void Start()
    {
        pauseAction = InputSystem.actions.FindAction("Pause");
        camScript = GameObject.FindGameObjectWithTag("Camera Manager").GetComponent<Camera_Script>();

        PauseMenu.SetActive(false);
    }

    void Update()
    {
        if (pauseAction.IsPressed())
        {
            PauseGame();
        }
        else if (PauseMenu.activeSelf == true && pauseAction.IsPressed())
        {
            ResumeGame();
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
}
