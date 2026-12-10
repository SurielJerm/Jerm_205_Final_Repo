using UnityEngine;
using UnityEngine.InputSystem;

public class Camera_Script : MonoBehaviour
{
    UI_Script uiScript;

    //Main Camera Stuff
    public Camera MainCam;
    public GameObject Pointer;
    public GameObject Pointer3;
    [SerializeField] float camSpeed = 0f;
    [SerializeField] float clampX = 0f;
    [SerializeField] float clampY = 0f;
    [SerializeField] float defaultRotX = 0f;
    [SerializeField] float defaultRotY = 0f;
    float xRotation;
    float yRotation;

    //Planet Camera Stuff
    public Camera Cam1;
    public Camera Cam2;
    public Camera Cam3;
    public GameObject Pointer2;
    
    //Inputs
    InputAction lookAction;
    public InputAction clickAction;
    public InputAction rightClickAction;
    public InputAction cursorAction;
    
    
    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");
        clickAction = InputSystem.actions.FindAction("Click");
        rightClickAction = InputSystem.actions.FindAction("RightClick");
        cursorAction = InputSystem.actions.FindAction("Point");

        uiScript = GameObject.FindGameObjectWithTag("UI Manager").GetComponent<UI_Script>();

        Cam1.gameObject.SetActive(false);
        Cam2.gameObject.SetActive(false);
        Cam3.gameObject.SetActive(false);
        Pointer2.SetActive(false);
        Pointer3.SetActive(false);

        MainCam.gameObject.SetActive(true);
        Pointer.SetActive(true);
    }


    void Update()
    {
        if (MainCam.gameObject.activeSelf && uiScript.PauseMenu.activeSelf == false)
        {
            CamMovement();
        }
        else if (Cam1.gameObject.activeSelf || Cam2.gameObject.activeSelf || Cam3.gameObject.activeSelf)
        {
            CursorMovement();

            //Exit Planet Cam
            if (rightClickAction.IsPressed())
            {
                ReturnToMain();
            }
        }
        else if (uiScript.PauseMenu.activeSelf == true)
        {
            PauseControl();
        }
    }

    void FixedUpdate()
    {
        if (MainCam.gameObject.activeSelf && clickAction.IsPressed())
        {
            CameraSwap();
        }
    }

    #region Main Camera
    public void CamMovement()
    {
        //Cursor
        Pointer2.SetActive(false);
        Pointer3.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Pointer.SetActive(true);

        //Rotation with Mouse
        Vector2 lookInput = lookAction.ReadValue<Vector2>();
        float x = lookInput.x * Time.deltaTime * camSpeed;
        float y = lookInput.y * Time.deltaTime * camSpeed;
        yRotation += x;
        xRotation -= y;
        xRotation = Mathf.Clamp(xRotation, -clampX, clampX);
        yRotation = Mathf.Clamp(yRotation, -clampY, clampY);

        MainCam.transform.rotation = Quaternion.Euler(xRotation + defaultRotX, yRotation + defaultRotY, 0f);
    }
    
    void MouseOverlap() 
    {
        Ray mouseRay = MainCam.ViewportPointToRay(new Vector3 (0.5f, 0.5f, 0f));
        RaycastHit mouseHit = new RaycastHit();

        if (Physics.Raycast(mouseRay, out mouseHit))
        {
            Debug.Log(mouseHit.collider.gameObject.name);
        }
    }
    #endregion

    #region Swapping Cameras
    void CameraSwap()
    {
        Ray selectRay = MainCam.ViewportPointToRay(new Vector3 (0.5f, 0.5f, 0f));
        RaycastHit selectHit = new RaycastHit();

        if (Physics.Raycast(selectRay, out selectHit) && selectHit.collider.gameObject.CompareTag("Planet1"))
        {
            Pointer.SetActive(false);
            MainCam.gameObject.SetActive(false);

            Cam1.gameObject.SetActive(true);
            Pointer2.SetActive(true);
        }
        else if (Physics.Raycast(selectRay, out selectHit) && selectHit.collider.gameObject.CompareTag("Planet2"))
        {
            Pointer.SetActive(false);
            MainCam.gameObject.SetActive(false);

            Cam2.gameObject.SetActive(true);
            Pointer2.SetActive(true);
        }
        else if (Physics.Raycast(selectRay, out selectHit) && selectHit.collider.gameObject.CompareTag("Planet3"))
        {
            Pointer.SetActive(false);
            MainCam.gameObject.SetActive(false);

            Cam3.gameObject.SetActive(true);
            Pointer2.SetActive(true);
        }
    }
    #endregion

    #region Planet Cameras
    void CursorMovement()
    {
        //Cursor
        Cursor.visible = false;
        Pointer.SetActive(false);
        Pointer3.SetActive(false);

        Cursor.lockState = CursorLockMode.Confined;
        Pointer2.SetActive(true);

        //Movement
        Vector2 cursorInput = cursorAction.ReadValue<Vector2>();
        float x = cursorInput.x;
        float y = cursorInput.y;
        Pointer2.transform.position = new Vector3(x, y, 0f);
    }

    public void ReturnToMain()
    {
            Cam1.gameObject.SetActive(false);
            Cam2.gameObject.SetActive(false);
            Cam3.gameObject.SetActive(false);
            Pointer2.SetActive(false);

            MainCam.gameObject.SetActive(true);
            Pointer.SetActive(true);
    }
    #endregion

    #region During Pause
    void PauseControl()
    {
        //Cursor
        Cursor.visible = false;
        Pointer.SetActive(false);
        Pointer2.SetActive(false);

        Cursor.lockState = CursorLockMode.Confined;
        Pointer3.SetActive(true);

        //Movement
        Vector2 cursorInput = cursorAction.ReadValue<Vector2>();
        float x = cursorInput.x;
        float y = cursorInput.y;
        Pointer3.transform.position = new Vector3(x, y, 0f);
    }
    #endregion
}
