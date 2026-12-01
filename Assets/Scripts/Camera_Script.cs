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
    [SerializeField] float defaultRotation = 0f;
    float xRotation;
    float yRotation;
    
    
    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");
        clickAction = InputSystem.actions.FindAction("Click");

        MainCam.gameObject.SetActive(true);
        Pointer.SetActive(false);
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
        Vector2 lookInput = lookAction.ReadValue<Vector2>();
        float x = lookInput.x * Time.deltaTime * camSpeed;
        float y = lookInput.y * Time.deltaTime * camSpeed;
        
        yRotation += x;
        xRotation -= y;
        xRotation = Mathf.Clamp(xRotation, -clamp, clamp);
        transform.rotation = Quaternion.Euler(xRotation + defaultRotation, yRotation, 0f);
        
        Cursor.lockState = CursorLockMode.Locked;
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
            Cam1.gameObject.SetActive(true);
            Pointer2.SetActive(true);
            MainCam.gameObject.SetActive(false);
            Cursor.lockState = CursorLockMode.None;
        }
        else if (Physics.Raycast(selectRay, out selectHit) && selectHit.collider.gameObject.CompareTag("Planet2"))
        {
            Cam2.gameObject.SetActive(true);
            Pointer2.SetActive(true);
            MainCam.gameObject.SetActive(false);
            Cursor.lockState = CursorLockMode.None;
        }
        else if (Physics.Raycast(selectRay, out selectHit) && selectHit.collider.gameObject.CompareTag("Planet3"))
        {
            Cam3.gameObject.SetActive(true);
            Pointer2.SetActive(true);
            MainCam.gameObject.SetActive(false);
            Cursor.lockState = CursorLockMode.None;
        }
    }
    #endregion
}
