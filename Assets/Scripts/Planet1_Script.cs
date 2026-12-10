using UnityEngine;

public class Planet1_Script : MonoBehaviour
{
    #region Scripts
    UI_Script uiScript;
    Camera_Script camScript;
    Camera currentCam;
    Planet_Manager manager;
    Sun_Script sunScript;
    Planet2_Script planet2Script;
    Planet3_Script planet3Script;
    #endregion

    #region Planet 1 Variables
    
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiScript = GameObject.FindGameObjectWithTag("UI Manager").GetComponent<UI_Script>();
        camScript = GameObject.FindGameObjectWithTag("Camera Manager").GetComponent<Camera_Script>();
        manager = GameObject.FindFirstObjectByType<Planet_Manager>();
        sunScript = GameObject.FindFirstObjectByType<Sun_Script>();
        planet2Script = GameObject.FindFirstObjectByType<Planet2_Script>();
        planet3Script = GameObject.FindFirstObjectByType<Planet3_Script>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
