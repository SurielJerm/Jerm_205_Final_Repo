using UnityEngine;

public class Sun_Script : MonoBehaviour
{
    #region Scripts
    UI_Script uiScript;
    Camera_Script camScript;
    Camera currentCam;
    Planet_Manager manager;
    Planet1_Script planet1Script;
    Planet2_Script planet2Script;
    Planet3_Script planet3Script;
    #endregion

    #region Sun Variables
    public GameObject Sun;
    public GameObject Sun2;
    public GameObject Sun3;
    public GameObject Sun4;
    public float sunPower = 0f;
    Vector3 sunGrow;
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiScript = GameObject.FindGameObjectWithTag("UI Manager").GetComponent<UI_Script>();
        camScript = GameObject.FindGameObjectWithTag("Camera Manager").GetComponent<Camera_Script>();
        manager = GameObject.FindFirstObjectByType<Planet_Manager>();
        planet1Script = GameObject.FindFirstObjectByType<Planet1_Script>();
        planet2Script = GameObject.FindFirstObjectByType<Planet2_Script>();
        planet3Script = GameObject.FindFirstObjectByType<Planet3_Script>();

        Sun2.SetActive(false);
        Sun3.SetActive(false);
        Sun4.SetActive(false);
        sunGrow = new Vector3(.5f,.5f,.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (sunPower == 3)
        {
            Sun4.transform.localScale += sunGrow;
        }
        if (Sun4.transform.localScale == new Vector3(30f,30f,30f))
        {
            uiScript.QuitToMain();
        }
    }

    public void SunLife()
    {
        if (planet3Script.lonelyMeter.value == 10)
        {
            sunPower += 1f;
        }

        if (sunPower == 0)
        {
            Sun.SetActive(true);
        }
        else if (sunPower == 1)
        {
            Sun.SetActive(false);
            Sun2.SetActive(true);
            
        }
        else if (sunPower == 2)
        {
            Sun2.SetActive(false);
            Sun3.SetActive(true);
            
        }
        else if (sunPower == 3)
        {
            Sun3.SetActive(false);
            Sun4.SetActive(true);
        }
    }
}
