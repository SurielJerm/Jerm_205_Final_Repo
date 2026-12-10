using UnityEngine;
using UnityEngine.UIElements;

public class Planet3_Script : MonoBehaviour
{
    #region Scripts
    UI_Script uiScript;
    Camera_Script camScript;
    Camera currentCam;
    Planet_Manager manager;
    Sun_Script sunScript;
    Planet1_Script planet1Script;
    Planet2_Script planet2Script;
    #endregion

    #region Planet 3 Variables 
    public GameObject P3Menu1;
    public GameObject P3Therapy;
    public GameObject P3Happy;
    public GameObject sadEyes;
    public GameObject sadMouth;
    public GameObject talkingMouth;
    public GameObject happyFace;
    public Slider lonelyMeter;
    public float relief = 0f;
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiScript = GameObject.FindGameObjectWithTag("UI Manager").GetComponent<UI_Script>();
        camScript = GameObject.FindGameObjectWithTag("Camera Manager").GetComponent<Camera_Script>();
        manager = GameObject.FindFirstObjectByType<Planet_Manager>();
        sunScript = GameObject.FindFirstObjectByType<Sun_Script>();
        planet1Script = GameObject.FindFirstObjectByType<Planet1_Script>();
        planet2Script = GameObject.FindFirstObjectByType<Planet2_Script>();
        //lonelyMeter.value = 0f;
        P3Menu1.SetActive(false);
        P3Therapy.SetActive(false);
        P3Happy.SetActive(false);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // if (camScript.Cam3.gameObject.activeSelf == true && lonelyMeter.value < 10f)
        // {
        //     Planet3Sad();
        // }
        // else if (camScript.Cam3.gameObject.activeSelf == true && lonelyMeter.value == 10f)
        // {
        //     Planet3Happy();
        // }
    }

    #region Phases
    // public void Planet3Sad()
    // {
    //     sadEyes.SetActive(true);
    //     sadMouth.SetActive(true);
    //     //sadEyes.transform.LookAt(camScript.Cam3.transform);
    //     //sadMouth.transform.LookAt(camScript.Cam3.transform);
    // }

    // public void Therapy3()
    // {
    //     P3Menu1.SetActive(false);

    //     P3Therapy.SetActive(true);
    //     if (camScript.clickAction.IsInProgress())
    //     {
    //         sadMouth.SetActive(false);

    //         talkingMouth.SetActive(true);
    //         //talkingMouth.transform.LookAt(camScript.Cam3.transform);
    //         lonelyMeter.value += relief;
    //     }
    // }

    // public void Planet3Happy()
    // {
    //     P3Therapy.SetActive(false);

    //     P3Happy.SetActive(true);
    //     happyFace.SetActive(true);
    // }
    #endregion
}
