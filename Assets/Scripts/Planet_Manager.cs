using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Planet_Manager : MonoBehaviour
{
    #region Scripts
    UI_Script uiScript;
    Camera_Script camScript;
    Camera currentCam;
    Sun_Script sunScript;
    Planet1_Script planet1Script;
    Planet2_Script planet2Script;
    Planet3_Script planet3Script;
    #endregion

    #region Orbit Variables
    public Transform SunPos;
    [SerializeField] float speed = 0f;
    [SerializeField] float radius = 0f;
    [SerializeField] float height;
    [SerializeField] float num = 0f;
    #endregion


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiScript = GameObject.FindGameObjectWithTag("UI Manager").GetComponent<UI_Script>();
        camScript = GameObject.FindGameObjectWithTag("Camera Manager").GetComponent<Camera_Script>();
        planet1Script = GameObject.FindFirstObjectByType<Planet1_Script>();
        planet2Script = GameObject.FindFirstObjectByType<Planet2_Script>();
        planet3Script = GameObject.FindFirstObjectByType<Planet3_Script>();

        height = Random.Range(-5f, 5f);
    }

    void FixedUpdate()
    {
       Orbit();
       //Interact();
    }

    // public void Interact()
    // {
    //     if (camScript.MainCam.gameObject.activeSelf == true)
    //     {
    //         currentCam = camScript.MainCam;
    //     }
    //     else if (camScript.Cam1.gameObject.activeSelf == true)
    //     {
    //         currentCam = camScript.Cam1;
    //     }
    //     else if (camScript.Cam2.gameObject.activeSelf == true)
    //     {
    //         currentCam = camScript.Cam2;
    //     }
    //     else if (camScript.Cam3.gameObject.activeSelf == true)
    //     {
    //         currentCam = camScript.Cam3;
    //     }
        
    //     Ray interactRay = currentCam.ViewportPointToRay(new Vector3 (0.5f, 0.5f, 0f));
    //     RaycastHit interactHit = new RaycastHit();

    //     if (camScript.Cam3.gameObject.activeSelf == true && interactHit.collider.gameObject.CompareTag("Planet3") && planet3Script.lonelyMeter.value < 10f)
    //     {
    //         planet3Script.P3Menu1.SetActive(true);
    //     }
    // }

    #region Planet Orbit
    public void Orbit()
    {
        num += speed;
        float x = SunPos.position.x + radius * Mathf.Cos(num);
        float z = SunPos.position.z + radius * Mathf.Sin(num);
        transform.position = new Vector3(x, height, z);
        
    }
    #endregion
    
}
