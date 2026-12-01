using UnityEngine;
using UnityEngine.InputSystem;

public class Planet_Cam_Script : MonoBehaviour
{
    public Camera MainCam;
    public GameObject Pointer;
    public GameObject Pointer2;

    InputAction rightClickAction;
    InputAction cursorAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rightClickAction = InputSystem.actions.FindAction("RightClick");
        cursorAction = InputSystem.actions.FindAction("Point");
    }

    // Update is called once per frame
    void Update()
    {
        CursorMovement();
        
        //Exit Planet Cam
        if (rightClickAction.IsPressed())
        {
            ReturnToMain();
        }
    }

    void CursorMovement()
    {
        //Cursor
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
        Pointer.SetActive(false);
        Pointer2.gameObject.SetActive(true);

        //Movement
        Vector2 cursorInput = cursorAction.ReadValue<Vector2>();
        float x = cursorInput.x;
        float y = cursorInput.y;
        Pointer2.transform.position = new Vector3(x, y, 0f);
    }

    void ReturnToMain()
    {
            gameObject.SetActive(false);
            Pointer2.SetActive(false);

            MainCam.gameObject.SetActive(true);
            Pointer.SetActive(true);
    }
}
