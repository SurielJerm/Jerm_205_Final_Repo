using UnityEngine;
using UnityEngine.InputSystem;

public class Camera_Script : MonoBehaviour
{
    public Camera MainCam;
    public Camera Cam1;
    public Camera Cam2;
    public Camera Cam3;
    public GameObject Pointer;
    public GameObject Pointer2;

    InputAction lookAction;
    InputAction clickAction;
    [SerializeField] float camSpeed = 0f;
    [SerializeField] float clamp = 0f;
    [SerializeField] float defaultRotX = 0f;
    [SerializeField] float defaultRotY = 0f;
    float xRotation;
    float yRotation;
    
    
    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");
        clickAction = InputSystem.actions.FindAction("Click");

        MainCam.gameObject.SetActive(true);
        Cam1.gameObject.SetActive(false);
        Cam2.gameObject.SetActive(false);
        Cam3.gameObject.SetActive(false);
        Pointer2.SetActive(false);
    }


    void Update()
    {
        CamMovement();
    }

    void FixedUpdate()
    {
        MouseOverlap();

        //Click
        if (clickAction.IsPressed())
        {
            SelectPlanet();
        }
    }

    #region Camera Stuff
    void CamMovement()
    {
        //Cursor
        Cursor.lockState = CursorLockMode.Locked;
        Pointer.SetActive(true);
        Pointer2.SetActive(false);

        //Rotation with Mouse
        Vector2 lookInput = lookAction.ReadValue<Vector2>();
        float x = lookInput.x * Time.deltaTime * camSpeed;
        float y = lookInput.y * Time.deltaTime * camSpeed;
        yRotation += x;
        xRotation -= y;
        xRotation = Mathf.Clamp(xRotation, -clamp, clamp);
        transform.rotation = Quaternion.Euler(xRotation + defaultRotX, yRotation + defaultRotY, 0f);
    }
    #endregion

    #region Mouse Stuff
    void MouseOverlap() 
    {
        Ray mouseRay = Camera.main.ViewportPointToRay(new Vector3 (0.5f, 0.5f, 0f));
        RaycastHit mouseHit = new RaycastHit();

        if (Physics.Raycast(mouseRay, out mouseHit))
        {
            Debug.Log(mouseHit.collider.gameObject.name);
        }
    }

    void SelectPlanet()
    {
        Ray selectRay = Camera.main.ViewportPointToRay(new Vector3 (0.5f, 0.5f, 0f));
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
}
